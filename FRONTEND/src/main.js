import "./style.css";
import { api } from "./api.js";
import {
  guardarToken,
  cerrarSesion,
  estaAutenticado,
  obtenerDatosUsuario,
} from "./auth.js";

const app = document.querySelector("#app");

function getId(obj) {
  return obj?.usuarioId ?? obj?.id ?? obj?.UsuarioId ?? obj?.Id ?? "";
}

function init() {
  if (!estaAutenticado()) {
    renderLogin();
  } else {
    renderDashboard();
  }
}

/* ================= LOGIN ================= */
function renderLogin() {
  app.innerHTML = `
    <div class="login-wrapper">
      <div class="card login-card">
        <h2 style="margin-bottom: 0.4rem; color: var(--primary);">AulaDrive</h2>
        <p style="color: var(--muted); margin-bottom: 1.4rem; font-size: 0.9rem;">Ingresa con tu código de usuario</p>
        <form id="login-form">
          <div class="form-group">
            <label>Usuario</label>
            <input type="text" id="usuario" required placeholder="Ej. ADM00001, M0000001 o A0000001" />
          </div>
          <div class="form-group">
            <label>Contraseña</label>
            <input type="password" id="contrasena" required placeholder="••••••••" />
          </div>
          <button type="submit" style="width: 100%;">Entrar</button>
          <p id="login-error" class="error-msg"></p>
        </form>
      </div>
    </div>
  `;

  document.querySelector("#login-form").addEventListener("submit", async (e) => {
    e.preventDefault();
    const usuario = document.querySelector("#usuario").value.trim();
    const contrasena = document.querySelector("#contrasena").value;
    const errorEl = document.querySelector("#login-error");
    errorEl.textContent = "";

    try {
      const datos = await api.login(usuario, contrasena);
      const token = datos?.token || datos?.accessToken || datos;
      if (!token || typeof token !== "string") {
        throw new Error("No se recibió el token JWT del servidor.");
      }
      guardarToken(token);
      renderDashboard();
    } catch (err) {
      errorEl.textContent = err.message;
    }
  });
}

/* ================= NAVBAR COMPARTIDA ================= */
function renderNavbar(usuario) {
  return `
    <nav class="navbar">
      <h1 id="nav-home">AulaDrive</h1>
      <div class="nav-user">
        <button id="btn-notificaciones" class="secondary sm">Notificaciones</button>
        <span>${usuario?.nombre}</span>
        <span class="badge">${usuario?.rol}</span>
        <button id="btn-logout" class="secondary sm">Salir</button>
      </div>
    </nav>
  `;
}

function bindNavbarEvents() {
  document.querySelector("#nav-home")?.addEventListener("click", renderDashboard);
  document.querySelector("#btn-logout")?.addEventListener("click", cerrarSesion);
  document.querySelector("#btn-notificaciones")?.addEventListener("click", renderNotificaciones);
}

/* ================= DASHBOARD POR ROL ================= */
async function renderDashboard() {
  const usuario = obtenerDatosUsuario();
  const rol = usuario?.rol;

  app.innerHTML = `
    ${renderNavbar(usuario)}
    <div class="container">
      ${
        rol === "Administrador"
          ? `
        <div class="tabs">
          <button class="tab-btn active" id="tab-cursos">Gestión de Cursos</button>
          <button class="tab-btn" id="tab-usuarios">Gestión de Usuarios</button>
        </div>
      `
          : ""
      }
      <div id="vista-contenido"></div>
    </div>
  `;

  bindNavbarEvents();

  if (rol === "Administrador") {
    const tabCursos = document.querySelector("#tab-cursos");
    const tabUsuarios = document.querySelector("#tab-usuarios");

    tabCursos.addEventListener("click", () => {
      tabCursos.classList.add("active");
      tabUsuarios.classList.remove("active");
      renderCursosView(usuario);
    });

    tabUsuarios.addEventListener("click", () => {
      tabUsuarios.classList.add("active");
      tabCursos.classList.remove("active");
      renderUsuariosAdminView();
    });
  }

  renderCursosView(usuario);
}

/* ================= VISTA DE CURSOS ================= */
async function renderCursosView(usuario) {
  const contenedor = document.querySelector("#vista-contenido");
  const esAdmin = usuario?.rol === "Administrador";

  contenedor.innerHTML = `
    <div class="header-actions">
      <h2>${esAdmin ? "Todos los Cursos" : "Mis Cursos"}</h2>
      ${esAdmin ? `<button id="btn-nuevo-curso">+ Nuevo Curso</button>` : ""}
    </div>

    ${
      esAdmin
        ? `
      <div id="form-curso-container" class="card" style="display:none; margin-top: 1rem;">
        <h3 style="margin-bottom: 1rem;">Crear Nuevo Curso</h3>
        <form id="form-crear-curso">
          <div class="form-row">
            <div class="form-group">
              <label>Nombre del curso</label>
              <input type="text" id="curso-nombre" required />
            </div>
            <div class="form-group">
              <label>Maestro Responsable</label>
              <select id="curso-maestro" required>
                <option value="">Cargando maestros...</option>
              </select>
            </div>
          </div>
          <div class="form-group">
            <label>Descripción</label>
            <textarea id="curso-desc" rows="2"></textarea>
          </div>
          <button type="submit">Guardar Curso</button>
          <button type="button" id="btn-cancelar-curso" class="secondary">Cancelar</button>
        </form>
      </div>
    `
        : ""
    }

    <div id="cursos-grid" class="grid"><p>Cargando cursos...</p></div>
  `;

  if (esAdmin) {
    const formContainer = document.querySelector("#form-curso-container");
    document.querySelector("#btn-nuevo-curso").addEventListener("click", async () => {
      formContainer.style.display = "block";
      const selectMaestro = document.querySelector("#curso-maestro");
      try {
        let maestros = await api.obtenerUsuarios("Maestro");
        if (!maestros || maestros.length === 0) {
          const todos = await api.obtenerUsuarios();
          maestros = (todos || []).filter((u) =>
            (u.rolNombre || u.rol || "").toLowerCase().includes("maestro")
          );
        }
        if (!maestros || maestros.length === 0) {
          selectMaestro.innerHTML = `<option value="">No hay maestros activos registrados</option>`;
          return;
        }
        selectMaestro.innerHTML = maestros
          .map(
            (m) =>
              `<option value="${getId(m)}">${m.usuario || m.codigoUsuario || ""} - ${m.nombre} ${m.apellidoPaterno || ""}</option>`
          )
          .join("");
      } catch (e) {
        selectMaestro.innerHTML = `<option value="">Error cargando maestros</option>`;
      }
    });

    document.querySelector("#btn-cancelar-curso").addEventListener("click", () => {
      formContainer.style.display = "none";
    });

    document.querySelector("#form-crear-curso").addEventListener("submit", async (e) => {
      e.preventDefault();
      const maestroId = parseInt(document.querySelector("#curso-maestro").value);
      if (isNaN(maestroId) || maestroId <= 0) {
        return alert("Selecciona un maestro responsable de la lista.");
      }
      try {
        await api.crearCurso({
          nombre: document.querySelector("#curso-nombre").value.trim(),
          descripcion: document.querySelector("#curso-desc").value.trim() || null,
          maestroResponsableId: maestroId,
        });
        formContainer.style.display = "none";
        cargarCursos(usuario);
      } catch (err) {
        alert("Error al crear curso: " + err.message);
      }
    });
  }

  cargarCursos(usuario);
}

async function cargarCursos(usuario) {
  const grid = document.querySelector("#cursos-grid");
  try {
    const cursos = await api.obtenerCursos();
    if (!cursos || cursos.length === 0) {
      grid.innerHTML = `<p style="color: var(--muted);">No hay cursos registrados.</p>`;
      return;
    }

    grid.innerHTML = cursos
      .map((c) => {
        const id = c.cursoId ?? c.id ?? c.CursoId ?? c.Id;
        return `
        <div class="card curso-card">
          <div>
            <div style="display:flex; justify-content:space-between; align-items:start; gap:0.5rem;">
              <h3>${c.nombre}</h3>
              ${c.activo === false ? `<span class="badge danger">Inactivo</span>` : ""}
            </div>
            <p style="margin-top:0.4rem; color:var(--muted); font-size:0.9rem;">${c.descripcion || "Sin descripción"}</p>
            ${c.nombreMaestro ? `<p style="margin-top:0.6rem; font-size:0.82rem;"><strong>Maestro:</strong> ${c.nombreMaestro}</p>` : ""}
          </div>
          <div style="display:flex; gap:0.5rem;">
            <button class="btn-ver-curso" style="flex:1;" data-id="${id}" data-nombre="${c.nombre}">
              ${usuario?.rol === "Administrador" ? "Gestionar Alumnos" : "Entrar al curso"}
            </button>
          </div>
        </div>
      `;
      })
      .join("");

    document.querySelectorAll(".btn-ver-curso").forEach((btn) => {
      btn.addEventListener("click", () => {
        if (usuario?.rol === "Administrador") {
          renderInscripcionesAdmin(btn.dataset.id, btn.dataset.nombre);
        } else {
          renderDetalleCurso(btn.dataset.id, btn.dataset.nombre);
        }
      });
    });
  } catch (err) {
    grid.innerHTML = `<p class="error-msg">Error: ${err.message}</p>`;
  }
}

/* ================= ADMIN: INSCRIPCIONES POR CURSO ================= */
async function renderInscripcionesAdmin(cursoId, nombreCurso) {
  const usuario = obtenerDatosUsuario();
  app.innerHTML = `
    ${renderNavbar(usuario)}
    <div class="container">
      <div class="header-actions">
        <h2>Inscripciones: ${nombreCurso}</h2>
        <button id="btn-volver" class="secondary">← Volver</button>
      </div>

      <div class="card" style="margin-top:1rem;">
        <h3 style="margin-bottom:0.8rem;">Inscribir Alumno</h3>
        <form id="form-inscribir" style="display:flex; gap:0.75rem;">
          <select id="select-alumno" required>
            <option value="">Cargando alumnos...</option>
          </select>
          <button type="submit">Inscribir</button>
        </form>
      </div>

      <div id="tabla-inscritos" style="margin-top:1.25rem;">Cargando inscritos...</div>
    </div>
  `;

  bindNavbarEvents();
  document.querySelector("#btn-volver").addEventListener("click", renderDashboard);

  const selectAlumno = document.querySelector("#select-alumno");
  try {
    let alumnos = await api.obtenerUsuarios("Alumno");
    if (!alumnos || alumnos.length === 0) {
      const todos = await api.obtenerUsuarios();
      alumnos = (todos || []).filter((u) =>
        (u.rolNombre || u.rol || "").toLowerCase().includes("alumno")
      );
    }
    selectAlumno.innerHTML = (alumnos || [])
      .map(
        (a) =>
          `<option value="${getId(a)}">${a.usuario || a.codigoUsuario || ""} - ${a.nombre} ${a.apellidoPaterno || ""}</option>`
      )
      .join("");
  } catch (e) {
    selectAlumno.innerHTML = `<option value="">No se pudieron cargar alumnos</option>`;
  }

  document.querySelector("#form-inscribir").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
      await api.inscribirAlumno(parseInt(cursoId), parseInt(selectAlumno.value));
      cargarInscritos();
    } catch (err) {
      alert("Error al inscribir: " + err.message);
    }
  });

  async function cargarInscritos() {
    const cont = document.querySelector("#tabla-inscritos");
    try {
      const lista = await api.obtenerAlumnosCurso(cursoId);
      if (!lista || lista.length === 0) {
        cont.innerHTML = `<p style="color:var(--muted);">Aún no hay alumnos inscritos en este curso.</p>`;
        return;
      }
      cont.innerHTML = `
        <table>
          <thead>
            <tr>
              <th>Código</th>
              <th>Alumno</th>
              <th>Acción</th>
            </tr>
          </thead>
          <tbody>
            ${lista
              .map(
                (i) => `
              <tr>
                <td>${i.usuario || i.codigoUsuario || i.alumnoId}</td>
                <td>${i.nombreAlumno || i.nombre || "Alumno #" + i.alumnoId}</td>
                <td>
                  <button class="danger sm btn-baja" data-id="${i.inscripcionId || i.id}">Dar de baja</button>
                </td>
              </tr>
            `
              )
              .join("")}
          </tbody>
        </table>
      `;
      document.querySelectorAll(".btn-baja").forEach((btn) => {
        btn.addEventListener("click", async () => {
          if (!confirm("¿Desinscribir alumno del curso?")) return;
          try {
            await api.desinscribirAlumno(btn.dataset.id);
            cargarInscritos();
          } catch (err) {
            alert(err.message);
          }
        });
      });
    } catch (err) {
      cont.innerHTML = `<p class="error-msg">${err.message}</p>`;
    }
  }

  cargarInscritos();
}

/* ================= ADMIN: USUARIOS ================= */
async function renderUsuariosAdminView() {
  const contenedor = document.querySelector("#vista-contenido");
  contenedor.innerHTML = `
    <div class="header-actions">
      <h2>Usuarios del Sistema</h2>
      <button id="btn-nuevo-usuario">+ Nuevo Usuario</button>
    </div>

    <div id="form-usuario-box" class="card" style="display:none; margin-top:1rem;">
      <h3 style="margin-bottom:0.8rem;">Registrar Usuario</h3>
      <form id="form-crear-usuario">
        <div class="form-row">
          <div class="form-group">
            <label>Código de Usuario</label>
            <input type="text" id="u-usuario" required placeholder="Ej. A0000002 o M0000002" />
          </div>
          <div class="form-group">
            <label>Contraseña</label>
            <input type="password" id="u-pass" required />
          </div>
        </div>
        <div class="form-row">
          <div class="form-group">
            <label>Nombre</label>
            <input type="text" id="u-nombre" required />
          </div>
          <div class="form-group">
            <label>Apellido Paterno</label>
            <input type="text" id="u-ap-pat" required />
          </div>
        </div>
        <div class="form-row">
          <div class="form-group">
            <label>Apellido Materno (opcional)</label>
            <input type="text" id="u-ap-mat" />
          </div>
          <div class="form-group">
            <label>Rol</label>
            <select id="u-rol" required>
              <option value="3">Alumno</option>
              <option value="2">Maestro</option>
              <option value="1">Administrador</option>
            </select>
          </div>
        </div>
        <button type="submit">Registrar</button>
        <button type="button" id="btn-cancel-u" class="secondary">Cancelar</button>
      </form>
    </div>

    <div id="tabla-usuarios" style="margin-top:1rem;">Cargando usuarios...</div>
  `;

  const box = document.querySelector("#form-usuario-box");
  document.querySelector("#btn-nuevo-usuario").addEventListener("click", async () => {
    box.style.display = "block";
    try {
      const roles = await api.obtenerRoles();
      if (roles?.length) {
        document.querySelector("#u-rol").innerHTML = roles
          .map((r) => `<option value="${r.rolId || r.id}">${r.nombre}</option>`)
          .join("");
      }
    } catch (_) {}
  });

  document.querySelector("#btn-cancel-u").addEventListener("click", () => {
    box.style.display = "none";
  });

  document.querySelector("#form-crear-usuario").addEventListener("submit", async (e) => {
    e.preventDefault();
    try {
      await api.crearUsuario({
        usuario: document.querySelector("#u-usuario").value.trim(),
        contrasena: document.querySelector("#u-pass").value,
        rolId: parseInt(document.querySelector("#u-rol").value),
        nombre: document.querySelector("#u-nombre").value.trim(),
        apellidoPaterno: document.querySelector("#u-ap-pat").value.trim(),
        apellidoMaterno: document.querySelector("#u-ap-mat").value.trim() || null,
      });
      box.style.display = "none";
      cargarTablaUsuarios();
    } catch (err) {
      alert("Error: " + err.message);
    }
  });

  async function cargarTablaUsuarios() {
    const cont = document.querySelector("#tabla-usuarios");
    try {
      const usuarios = await api.obtenerUsuarios();
      cont.innerHTML = `
        <table>
          <thead>
            <tr>
              <th>Usuario</th>
              <th>Nombre</th>
              <th>Rol</th>
              <th>Estado</th>
            </tr>
          </thead>
          <tbody>
            ${(usuarios || [])
              .map(
                (u) => `
              <tr>
                <td><strong>${u.usuario || u.codigoUsuario || "-"}</strong></td>
                <td>${u.nombre} ${u.apellidoPaterno || ""} ${u.apellidoMaterno || ""}</td>
                <td><span class="badge">${u.rolNombre || u.rol || ""}</span></td>
                <td>
                  <span class="badge ${u.activo ? "success" : "danger"}">
                    ${u.activo ? "Activo" : "Inactivo"}
                  </span>
                </td>
              </tr>
            `
              )
              .join("")}
          </tbody>
        </table>
      `;
    } catch (err) {
      cont.innerHTML = `<p class="error-msg">${err.message}</p>`;
    }
  }

  cargarTablaUsuarios();
}

/* ================= MAESTRO Y ALUMNO: CURSO Y ACTIVIDADES ================= */
async function renderDetalleCurso(cursoId, nombreCurso) {
  const usuario = obtenerDatosUsuario();
  const esMaestro = usuario?.rol === "Maestro";

  app.innerHTML = `
    ${renderNavbar(usuario)}
    <div class="container">
      <div class="header-actions">
        <h2>${nombreCurso}</h2>
        <div style="display:flex; gap:0.5rem;">
          ${!esMaestro ? `<button id="btn-mis-calif" class="secondary">Mis Calificaciones</button>` : ""}
          ${esMaestro ? `<button id="btn-nueva-act">+ Nueva Actividad</button>` : ""}
          <button id="btn-volver" class="secondary">← Volver</button>
        </div>
      </div>

      ${
        esMaestro
          ? `
        <div id="form-act-container" class="card" style="display:none; margin-top: 1rem;">
          <h3 style="margin-bottom: 1rem;">Publicar Actividad</h3>
          <form id="form-crear-act">
            <div class="form-group">
              <label>Título</label>
              <input type="text" id="act-titulo" required />
            </div>
            <div class="form-group">
              <label>Instrucciones</label>
              <textarea id="act-instrucciones" rows="3" required></textarea>
            </div>
            <div class="form-group">
              <label>Fecha límite</label>
              <input type="datetime-local" id="act-fecha" required />
            </div>
            <button type="submit">Publicar</button>
            <button type="button" id="btn-cancelar-act" class="secondary">Cancelar</button>
          </form>
        </div>
      `
          : ""
      }

      <div id="lista-actividades" style="margin-top: 1.5rem;">Cargando actividades...</div>
    </div>
  `;

  bindNavbarEvents();
  document.querySelector("#btn-volver").addEventListener("click", renderDashboard);

  if (!esMaestro) {
    document.querySelector("#btn-mis-calif").addEventListener("click", () => {
      renderCalificacionesAlumno(usuario.id, cursoId, nombreCurso);
    });
  }

  if (esMaestro) {
    const formAct = document.querySelector("#form-act-container");
    document.querySelector("#btn-nueva-act").addEventListener("click", () => {
      formAct.style.display = "block";
    });
    document.querySelector("#btn-cancelar-act").addEventListener("click", () => {
      formAct.style.display = "none";
    });
    document.querySelector("#form-crear-act").addEventListener("submit", async (e) => {
      e.preventDefault();
      try {
        await api.crearActividad({
          cursoId: parseInt(cursoId),
          titulo: document.querySelector("#act-titulo").value.trim(),
          instrucciones: document.querySelector("#act-instrucciones").value.trim(),
          fechaLimite: document.querySelector("#act-fecha").value,
        });
        formAct.style.display = "none";
        cargarActividades(cursoId, esMaestro);
      } catch (err) {
        alert("Error: " + err.message);
      }
    });
  }

  cargarActividades(cursoId, esMaestro);
}

async function cargarActividades(cursoId, esMaestro) {
  const contenedor = document.querySelector("#lista-actividades");
  try {
    const actividades = esMaestro
      ? await api.obtenerActividadesMaestro(cursoId)
      : await api.obtenerActividadesAlumno(cursoId);

    if (!actividades || actividades.length === 0) {
      contenedor.innerHTML = `<p style="color: var(--muted);">No hay actividades en este curso.</p>`;
      return;
    }

    contenedor.innerHTML = actividades
      .map((act) => {
        const actId = act.actividadId || act.id;
        const fecha = act.fechaLimite;
        const textoInstrucciones = act.instrucciones || act.descripcion || "";
        return `
        <div class="card actividad-item">
          <div class="header-actions">
            <h3>${act.titulo}</h3>
            ${act.cerrada || act.estado === "Cerrada" ? `<span class="badge danger">Cerrada</span>` : `<span class="badge success">Abierta</span>`}
          </div>
          <p style="margin: 0.5rem 0;">${textoInstrucciones}</p>
          ${fecha ? `<p style="font-size: 0.82rem; color: var(--muted);">Fecha límite: ${new Date(fecha).toLocaleString()}</p>` : ""}

          ${
            esMaestro
              ? `
            <div style="margin-top:0.9rem; display:flex; gap:0.5rem;">
              <button class="sm btn-ver-entregas" data-id="${actId}" data-titulo="${act.titulo}">Ver Entregas y Calificar</button>
              <button class="sm secondary btn-cerrar-act" data-id="${actId}">Cerrar Actividad</button>
            </div>
            <div id="entregas-act-${actId}"></div>
          `
              : `
            <div class="entrega-box">
              <div class="form-row">
                <input type="text" id="texto-${actId}" placeholder="Comentario o texto de entrega..." />
                <input type="url" id="drive-${actId}" placeholder="Enlace de Google Drive (https://...)" />
              </div>
              <button class="sm btn-entregar" style="margin-top:0.6rem;" data-id="${actId}">Enviar Entrega</button>
            </div>
          `
          }
        </div>
      `;
      })
      .join("");

    if (esMaestro) {
      document.querySelectorAll(".btn-cerrar-act").forEach((btn) => {
        btn.addEventListener("click", async () => {
          try {
            await api.cerrarActividad(btn.dataset.id);
            cargarActividades(cursoId, esMaestro);
          } catch (err) {
            alert(err.message);
          }
        });
      });

      document.querySelectorAll(".btn-ver-entregas").forEach((btn) => {
        btn.addEventListener("click", () => cargarEntregasMaestro(btn.dataset.id));
      });
    } else {
      document.querySelectorAll(".btn-entregar").forEach((btn) => {
        btn.addEventListener("click", async () => {
          const actId = btn.dataset.id;
          const textoEntrega = document.querySelector(`#texto-${actId}`).value.trim();
          const enlaceDrive = document.querySelector(`#drive-${actId}`).value.trim();

          if (!textoEntrega && !enlaceDrive) {
            return alert("Escribe un texto de entrega o pega un enlace de Drive.");
          }

          try {
            await api.crearEntrega({
              actividadId: parseInt(actId),
              textoEntrega: textoEntrega || null,
              enlaceDrive: enlaceDrive || null,
            });
            alert("¡Entrega registrada correctamente!");
          } catch (err) {
            alert("Error al entregar: " + err.message);
          }
        });
      });
    }
  } catch (err) {
    contenedor.innerHTML = `<p class="error-msg">Error: ${err.message}</p>`;
  }
}

/* ================= MAESTRO: REVISAR ENTREGAS Y CALIFICAR ================= */
async function cargarEntregasMaestro(actividadId) {
  const zona = document.querySelector(`#entregas-act-${actividadId}`);
  zona.innerHTML = `<p style="margin-top:0.75rem;">Cargando entregas...</p>`;

  try {
    const entregas = await api.obtenerEntregasMaestro(actividadId);
    if (!entregas || entregas.length === 0) {
      zona.innerHTML = `<p style="margin-top:0.75rem; color:var(--muted); font-size:0.88rem;">Ningún alumno ha entregado aún.</p>`;
      return;
    }

    zona.innerHTML = entregas
      .map((ent) => {
        const entId = ent.entregaId || ent.id;
        return `
        <div class="entrega-box">
          <p><strong>${ent.nombreAlumno || "Alumno #" + ent.alumnoId}</strong></p>
          ${ent.textoEntrega ? `<p style="font-size:0.88rem; margin-top:0.3rem;">${ent.textoEntrega}</p>` : ""}
          ${ent.enlaceDrive ? `<p style="font-size:0.88rem; margin-top:0.3rem;"><a href="${ent.enlaceDrive}" target="_blank">Abrir enlace de Drive</a></p>` : ""}
          <div style="display:flex; gap:0.5rem; margin-top:0.6rem; align-items:center;">
            <input type="number" id="cal-${entId}" min="0" max="100" placeholder="0-100" style="width:95px;" value="${ent.calificacion ?? ""}" />
            <input type="text" id="obs-${entId}" placeholder="Observaciones..." value="${ent.observaciones ?? ""}" />
            <button class="sm success btn-calificar" data-id="${entId}">Guardar Nota</button>
          </div>
        </div>
      `;
      })
      .join("");

    zona.querySelectorAll(".btn-calificar").forEach((btn) => {
      btn.addEventListener("click", async () => {
        const entId = btn.dataset.id;
        const cal = parseInt(document.querySelector(`#cal-${entId}`).value);
        const obs = document.querySelector(`#obs-${entId}`).value.trim();

        if (isNaN(cal)) return alert("Ingresa una calificación numérica válida.");

        try {
          await api.calificarEntrega({
            entregaId: parseInt(entId),
            calificacion: cal,
            observaciones: obs || null,
          });
          alert("Calificación guardada.");
        } catch (err) {
          alert("Error al calificar: " + err.message);
        }
      });
    });
  } catch (err) {
    zona.innerHTML = `<p class="error-msg">${err.message}</p>`;
  }
}

/* ================= ALUMNO: VER CALIFICACIONES ================= */
async function renderCalificacionesAlumno(alumnoId, cursoId, nombreCurso) {
  const usuario = obtenerDatosUsuario();
  app.innerHTML = `
    ${renderNavbar(usuario)}
    <div class="container">
      <div class="header-actions">
        <h2>Mis Calificaciones</h2>
        <button id="btn-back-curso" class="secondary">← Volver a ${nombreCurso}</button>
      </div>
      <div id="calif-list" style="margin-top:1rem;">Cargando calificaciones...</div>
    </div>
  `;

  bindNavbarEvents();
  document.querySelector("#btn-back-curso").addEventListener("click", () => {
    renderDetalleCurso(cursoId, nombreCurso);
  });

  const cont = document.querySelector("#calif-list");
  try {
    const lista = await api.obtenerCalificacionesAlumno(alumnoId);
    if (!lista || lista.length === 0) {
      cont.innerHTML = `<p style="color:var(--muted);">Aún no tienes calificaciones registradas.</p>`;
      return;
    }

    cont.innerHTML = `
      <table>
        <thead>
          <tr>
            <th>Curso / Actividad</th>
            <th>Calificación</th>
            <th>Observaciones</th>
          </tr>
        </thead>
        <tbody>
          ${lista
            .map(
              (c) => `
            <tr>
              <td>${c.tituloActividad || c.actividad || "Entrega #" + c.entregaId}</td>
              <td><strong>${c.calificacion}</strong></td>
              <td>${c.observaciones || "-"}</td>
            </tr>
          `
            )
            .join("")}
        </tbody>
      </table>
    `;
  } catch (err) {
    cont.innerHTML = `<p class="error-msg">${err.message}</p>`;
  }
}

/* ================= NOTIFICACIONES ================= */
async function renderNotificaciones() {
  const usuario = obtenerDatosUsuario();
  app.innerHTML = `
    ${renderNavbar(usuario)}
    <div class="container">
      <div class="header-actions">
        <h2>Notificaciones</h2>
        <button id="btn-volver-dash" class="secondary">← Volver</button>
      </div>
      <div id="notif-list" style="margin-top:1rem;">Cargando notificaciones...</div>
    </div>
  `;

  bindNavbarEvents();
  document.querySelector("#btn-volver-dash").addEventListener("click", renderDashboard);

  const cont = document.querySelector("#notif-list");
  try {
    const notifs = await api.obtenerNotificaciones();
    if (!notifs || notifs.length === 0) {
      cont.innerHTML = `<p style="color:var(--muted);">No tienes notificaciones.</p>`;
      return;
    }

    cont.innerHTML = notifs
      .map((n) => {
        const id = n.notificacionId || n.id;
        return `
        <div class="card" style="margin-bottom:0.75rem; display:flex; justify-content:space-between; align-items:center;">
          <div>
            <strong>${n.titulo}</strong>
            <p style="font-size:0.9rem; color:var(--muted); margin-top:0.25rem;">${n.mensaje}</p>
          </div>
          ${
            !n.leida
              ? `<button class="sm secondary btn-leer" data-id="${id}">Marcar leída</button>`
              : `<span class="badge success">Leída</span>`
          }
        </div>
      `;
      })
      .join("");

    document.querySelectorAll(".btn-leer").forEach((btn) => {
      btn.addEventListener("click", async () => {
        await api.marcarNotificacionLeida(btn.dataset.id);
        renderNotificaciones();
      });
    });
  } catch (err) {
    cont.innerHTML = `<p class="error-msg">${err.message}</p>`;
  }
}

init();
