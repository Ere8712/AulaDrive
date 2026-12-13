import { obtenerToken, cerrarSesion } from "./auth.js";

const API_URL = "http://localhost:5039/api";

async function request(endpoint, options = {}) {
  const token = obtenerToken();
  const headers = {
    "Content-Type": "application/json",
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
    ...options.headers,
  };

  const response = await fetch(`${API_URL}${endpoint}`, {
    ...options,
    headers,
  });

  if (response.status === 401) {
    cerrarSesion();
    throw new Error("Sesión expirada.");
  }

  const data = await response.json().catch(() => null);

  if (!response.ok || (data && data.exito === false)) {
    const mensaje =
      data?.mensaje ||
      data?.message ||
      data?.title ||
      (data?.errors ? Object.values(data.errors).flat().join(" | ") : null) ||
      "Error en la petición";
    throw new Error(mensaje);
  }

  return data?.datos !== undefined ? data.datos : data;
}

export const api = {
  login: (usuario, contrasena) =>
    request("/auth/login", {
      method: "POST",
      body: JSON.stringify({ usuario, contrasena }),
    }),

  obtenerUsuarios: (rolNombre = "") =>
    request(`/usuarios${rolNombre ? `?rolNombre=${encodeURIComponent(rolNombre)}` : ""}`),
  obtenerRoles: () => request("/usuarios/roles"),
  crearUsuario: (usuario) =>
    request("/usuarios", { method: "POST", body: JSON.stringify(usuario) }),
  cambiarEstadoUsuario: (usuarioId, activo) =>
    request(`/usuarios/${usuarioId}/estado`, {
      method: "PATCH",
      body: JSON.stringify({ activo }),
    }),

  obtenerCursos: () => request("/cursos"),
  crearCurso: (curso) =>
    request("/cursos", { method: "POST", body: JSON.stringify(curso) }),
  desactivarCurso: (cursoId) =>
    request(`/cursos/${cursoId}/desactivar`, { method: "PATCH" }),

  obtenerAlumnosCurso: (cursoId) => request(`/inscripciones/curso/${cursoId}`),
  inscribirAlumno: (cursoId, alumnoId) =>
    request("/inscripciones", {
      method: "POST",
      body: JSON.stringify({ cursoId, alumnoId }),
    }),
  desinscribirAlumno: (inscripcionId) =>
    request(`/inscripciones/${inscripcionId}`, { method: "DELETE" }),

  obtenerActividadesMaestro: (cursoId) =>
    request(`/actividades/curso/${cursoId}/maestro`),
  obtenerActividadesAlumno: (cursoId) =>
    request(`/actividades/curso/${cursoId}/alumno`),
  crearActividad: (actividad) =>
    request("/actividades", { method: "POST", body: JSON.stringify(actividad) }),
  cerrarActividad: (actividadId) =>
    request(`/actividades/${actividadId}/cerrar`, { method: "PATCH" }),

  obtenerEntregasMaestro: (actividadId) =>
    request(`/entregas/actividad/${actividadId}/maestro`),
  obtenerEntregaAlumno: (actividadId) =>
    request(`/entregas/actividad/${actividadId}/alumno`),
  crearEntrega: (entrega) =>
    request("/entregas", { method: "POST", body: JSON.stringify(entrega) }),
  actualizarEntrega: (entregaId, entrega) =>
    request(`/entregas/${entregaId}`, {
      method: "PUT",
      body: JSON.stringify(entrega),
    }),

  calificarEntrega: (calificacion) =>
    request("/calificaciones", {
      method: "POST",
      body: JSON.stringify(calificacion),
    }),
  obtenerCalificacionesAlumno: (alumnoId) =>
    request(`/calificaciones/alumno/${alumnoId}`),

  obtenerNotificaciones: () => request("/notificaciones"),
  marcarNotificacionLeida: (notificacionId) =>
    request(`/notificaciones/${notificacionId}/leer`, { method: "PATCH" }),
};
