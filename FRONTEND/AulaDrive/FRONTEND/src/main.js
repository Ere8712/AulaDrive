import "./style.css";
import { api } from "./api.js";
import {
  guardarToken,
  cerrarSesion,
  estaAutenticado,
  obtenerDatosUsuario,
} from "./auth.js";

const app = document.querySelector("#app");

function init() {
  if (!estaAutenticado()) {
    renderLogin();
  } else {
    renderDashboard();
  }
}

function renderLogin() {
  app.innerHTML = `
    <div class="login-wrapper">
      <div class="card login-card">
        <h2 style="margin-bottom: 0.5rem; color: var(--primary);">AulaDrive</h2>
        <p style="color: var(--muted); margin-bottom: 1.5rem; font-size: 0.9rem;">Inicia sesión con tu matrícula o clave</p>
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
      const res = await api.login(usuario, contrasena);
      const token = res.token || res.datos?.token || res.accessToken;
      if (!token) throw new Error("El servidor no devolvió un token válido.");
      guardarToken(token);
      renderDashboard();
    } catch (err) {
      errorEl.textContent = err.message;
    }
  });
}

async function renderDashboard() {
  const usuario = obtenerDatosUsuario();
  const esDocenteOAdmin = ["Maestro", "Administrador", "Admin"].includes(usuario?.rol);

  app.innerHTML = `
    <nav class="navbar">
      <h1>AulaDrive</h1>
      <div class="nav-user">
        <span>${usuario?.nombre}</span>
        <span class="badge">${usuario?.rol}</span>
        <button id="btn-logout" class="secondary">Salir</button>
      </div>
    </nav>
    <div class="container">
      <div class="header-actions">
        <h2>Mis Cursos</h2>
        ${esDocenteOAdmin ? `<button id="btn-nuevo-curso">+ Nuevo Curso</button>` : ""}
      </div>

      ${
        esDocenteOAdmin
          ? `
        <div id="form-curso-container" class="card" style="display:none; margin-top: 1rem;">
          <h3 style="margin-bottom: 1rem;">Crear Nuevo Curso</h3>
          <form id="form-crear-curso">
            <div class="form-group">
              <label>Nombre del curso</label>
              <input type="text" id="curso-nombre" required />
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

      <div id="cursos-grid" class="grid">
        <p>Cargando cursos...</p>
      </div>
    </div>
  `;

  document.querySelector("#btn-logout").addEventListener("click", cerrarSesion);

  if (esDocenteOAdmin) {
    const formContainer = document.querySelector("#form-curso-container");
    document.querySelector("#btn-nuevo-curso").addEventListener("click", () => {
      formContainer.style.display = "block";
    });
    document.querySelector("#btn-cancelar-curso").addEventListener("click", () => {
      formContainer.style.display = "none";
    });
    document.querySelector("#form-crear-curso").addEventListener("submit", async (e) => {
      e.preventDefault();
      try {
        await api.crearCurso({
          nombre: document.querySelector("#curso-nombre").value,
          descripcion: document.querySelector("#curso-desc").value,
          idMaestro: parseInt(usuario.id),
        });
        formContainer.style.display = "none";
        cargarCursos();
      } catch (err) {
        alert("Error al crear curso: " + err.message);
      }
    });
  }

  cargarCursos();
}

async function cargarCursos() {
  const grid = document.querySelector("#cursos-grid");
  try {
    const res = await api.obtenerCursos();
    const cursos = Array.isArray(res) ? res : res?.datos || [];

    if (cursos.length === 0) {
      grid.innerHTML = `<p style="color: var(--muted);">No hay cursos disponibles.</p>`;
      return;
    }

    grid.innerHTML = cursos
      .map(
        (c) => `
      <div class="card curso-card">
        <div>
          <h3>${c.nombre || c.titulo}</h3>
          <p>${c.descripcion || "Sin descripción"}</p>
          ${c.nombreMaestro ? `<p style="margin-top:0.5rem; font-size:0.8rem;">Prof: ${c.nombreMaestro}</p>` : ""}
        </div>
        <button class="btn-ver-curso" data-id="${c.idCurso || c.id}" data-nombre="${c.nombre || c.titulo}">
          Entrar al curso
        </button>
      </div>
    `
      )
      .join("");

    document.querySelectorAll(".btn-ver-curso").forEach((btn) => {
      btn.addEventListener("click", () => {
        renderDetalleCurso(btn.dataset.id, btn.dataset.nombre);
      });
    });
  } catch (err) {
    grid.innerHTML = `<p class="error-msg">Error cargando cursos: ${err.message}</p>`;
  }
}

async function renderDetalleCurso(idCurso, nombreCurso) {
  const usuario = obtenerDatosUsuario();
  const esDocente = ["Maestro", "Administrador", "Admin"].includes(usuario?.rol);

  app.innerHTML = `
    <nav class="navbar">
      <h1>AulaDrive</h1>
      <button id="btn-volver" class="secondary">← Volver a Cursos</button>
    </nav>
    <div class="container">
      <div class="header-actions">
        <h2>${nombreCurso}</h2>
        ${esDocente ? `<button id="btn-nueva-act">+ Nueva Actividad</button>` : ""}
      </div>

      ${
        esDocente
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
              <textarea id="act-desc" rows="3" required></textarea>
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

      <div id="lista-actividades" style="margin-top: 1.5rem;">
        <p>Cargando actividades...</p>
      </div>
    </div>
  `;

  document.querySelector("#btn-volver").addEventListener("click", renderDashboard);

  if (esDocente) {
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
          idCurso: parseInt(idCurso),
          titulo: document.querySelector("#act-titulo").value,
          descripcion: document.querySelector("#act-desc").value,
          fechaEntrega: document.querySelector("#act-fecha").value,
        });
        formAct.style.display = "none";
        cargarActividades(idCurso, esDocente, usuario.id);
      } catch (err) {
        alert("Error: " + err.message);
      }
    });
  }

  cargarActividades(idCurso, esDocente, usuario.id);
}

async function cargarActividades(idCurso, esDocente, idUsuario) {
  const contenedor = document.querySelector("#lista-actividades");
  try {
    const res = await api.obtenerActividadesPorCurso(idCurso);
    const actividades = Array.isArray(res) ? res : res?.datos || [];

    if (actividades.length === 0) {
      contenedor.innerHTML = `<p style="color: var(--muted);">No hay actividades publicadas en este curso.</p>`;
      return;
    }

    contenedor.innerHTML = actividades
      .map(
        (act) => `
      <div class="card actividad-item">
        <h3>${act.titulo}</h3>
        <p style="margin: 0.5rem 0;">${act.descripcion}</p>
        <p style="font-size: 0.8rem; color: var(--muted);">Entrega: ${new Date(act.fechaEntrega).toLocaleString()}</p>
        
        ${
          !esDocente
            ? `
          <div style="margin-top: 1rem; display: flex; gap: 0.5rem;">
            <input type="text" id="enlace-${act.idActividad || act.id}" placeholder="Pega aquí el enlace o comentario de tu entrega..." />
            <button class="btn-entregar" data-id="${act.idActividad || act.id}">Entregar</button>
          </div>
        `
            : ""
        }
      </div>
    `
      )
      .join("");

    if (!esDocente) {
      document.querySelectorAll(".btn-entregar").forEach((btn) => {
        btn.addEventListener("click", async () => {
          const idAct = btn.dataset.id;
          const contenido = document.querySelector(`#enlace-${idAct}`).value;
          if (!contenido) return alert("Escribe un enlace o comentario antes de entregar.");
          try {
            await api.crearEntrega({
              idActividad: parseInt(idAct),
              idAlumno: parseInt(idUsuario),
              rutaArchivo: contenido,
              comentarios: contenido,
            });
            alert("¡Tarea entregada con éxito!");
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

init();
