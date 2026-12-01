const TOKEN = "barbersleoToken";
const ROL = "barbersleoRol";
const CORREO = "barbersleoCorreo";

let alExpirar = () => {};
let alAvisar = () => {};

export function onExpirar(fn) {
  alExpirar = fn;
}

export function onAviso(fn) {
  alAvisar = fn;
}

export function avisar(texto) {
  alAvisar(texto);
}

export function leerSesion() {
  return {
    token: sessionStorage.getItem(TOKEN) || "",
    rol: sessionStorage.getItem(ROL) || "",
    correo: sessionStorage.getItem(CORREO) || ""
  };
}

export function guardarSesion(token, perfil) {
  sessionStorage.setItem(TOKEN, token);
  sessionStorage.setItem(ROL, perfil.rol);
  sessionStorage.setItem(CORREO, perfil.correo);
  return leerSesion();
}

export function cerrarSesion() {
  sessionStorage.clear();
}

export async function api(url, opciones = {}) {
  const headers = { ...(opciones.headers || {}) };
  const token = sessionStorage.getItem(TOKEN);
  if (token)
    headers.Authorization = `Bearer ${token}`;
  if (opciones.body)
    headers["Content-Type"] = "application/json";

  const respuesta = await fetch(url, { ...opciones, headers });
  if (respuesta.status === 401 && !url.endsWith("/login")) {
    cerrarSesion();
    alExpirar();
    throw new Error("La sesión expiró.");
  }
  if (!respuesta.ok)
    throw new Error(await leerError(respuesta));
  if (respuesta.status === 204)
    return null;
  const texto = await respuesta.text();
  return texto ? JSON.parse(texto) : null;
}

async function leerError(respuesta) {
  const data = await respuesta.json().catch(() => ({}));
  if (data.detail)
    return data.detail;
  if (data.title && data.status === 401)
    return "Correo o clave incorrectos.";
  if (data.errors) {
    const primero = Object.values(data.errors)[0];
    return Array.isArray(primero) ? primero[0] : String(primero);
  }
  return "No se pudo completar la operación.";
}

export async function subir(url, archivo) {
  const headers = {};
  const token = sessionStorage.getItem(TOKEN);
  if (token)
    headers.Authorization = `Bearer ${token}`;
  const datos = new FormData();
  datos.append("archivo", archivo);
  const respuesta = await fetch(url, { method: "POST", body: datos, headers });
  if (respuesta.status === 401) {
    cerrarSesion();
    alExpirar();
    throw new Error("La sesión expiró.");
  }
  if (!respuesta.ok)
    throw new Error(await leerError(respuesta));
  const texto = await respuesta.text();
  return texto ? JSON.parse(texto) : null;
}

export function dinero(valor) {
  return `S/ ${Number(valor).toFixed(2)}`;
}

export function fechaTexto(valor) {
  return new Date(valor).toLocaleString("es-PE", {
    day: "2-digit",
    month: "short",
    hour: "2-digit",
    minute: "2-digit"
  });
}

export function fechaInput(valor) {
  return String(valor).slice(0, 16);
}

export const diasSemana = ["Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo"];
