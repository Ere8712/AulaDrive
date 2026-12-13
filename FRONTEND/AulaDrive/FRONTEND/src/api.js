import { obtenerToken, cerrarSesion } from "./auth.js";

// Cambia el puerto si tu launchSettings.json usa otro (ej. 5214 o 7001)
const API_URL = "http://localhost:5000/api";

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

  if (!response.ok) {
    const mensaje = data?.mensaje || data?.message || data?.title || "Error en la petición";
    throw new Error(mensaje);
  }

  return data;
}

export const api = {
  login: (usuario, contrasena) =>
    request("/auth/login", {
      method: "POST",
      // Enviamos usuario/claveUsuario/nombreUsuario para que coincida con AuthSolicitudes.cs
      body: JSON.stringify({
        usuario,
        claveUsuario: usuario,
        nombreUsuario: usuario,
        contrasena,
      }),
    }),

  obtenerCursos: () => request("/cursos"),
  crearCurso: (curso) =>
    request("/cursos", { method: "POST", body: JSON.stringify(curso) }),

  inscribirAlumno: (datos) =>
    request("/inscripciones", { method: "POST", body: JSON.stringify(datos) }),

  obtenerActividadesPorCurso: (idCurso) => request(`/actividades/curso/${idCurso}`),
  crearActividad: (actividad) =>
    request("/actividades", { method: "POST", body: JSON.stringify(actividad) }),

  obtenerEntregasPorActividad: (idActividad) => request(`/entregas/actividad/${idActividad}`),
  crearEntrega: (entrega) =>
    request("/entregas", { method: "POST", body: JSON.stringify(entrega) }),

  calificarEntrega: (calificacion) =>
    request("/calificaciones", { method: "POST", body: JSON.stringify(calificacion) }),

  obtenerNotificaciones: () => request("/notificaciones"),
};
