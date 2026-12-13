const TOKEN_KEY = "auladrive_token";

export function guardarToken(token) {
  localStorage.setItem(TOKEN_KEY, token);
}

export function obtenerToken() {
  return localStorage.getItem(TOKEN_KEY);
}

export function cerrarSesion() {
  localStorage.removeItem(TOKEN_KEY);
  window.location.reload();
}

export function estaAutenticado() {
  return !!obtenerToken();
}

export function obtenerDatosUsuario() {
  const token = obtenerToken();
  if (!token) return null;
  try {
    const payloadBase64 = token.split(".")[1];
    const payloadJson = atob(payloadBase64.replace(/-/g, "+").replace(/_/g, "/"));
    const datos = JSON.parse(payloadJson);

    return {
      id: datos.nameid || datos.sub || datos["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"],
      nombre: datos.unique_name || datos.name || datos["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"] || "Usuario",
      rol: datos.role || datos["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || "Alumno"
    };
  } catch (e) {
    console.error("Error decodificando token:", e);
    return null;
  }
}
