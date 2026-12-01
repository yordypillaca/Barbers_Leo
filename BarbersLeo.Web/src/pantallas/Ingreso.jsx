import { useState } from "react";
import { api, guardarSesion } from "../api";
import Telefono, { armarTelefono, paisDe } from "../componentes/Telefono";

const vacio = {
  nombre: "",
  pais: "51",
  telefono: "",
  correo: "",
  clave: "",
  confirmar: ""
};

function reglasDe(clave, confirmar) {
  return [
    { texto: "Al menos 6 caracteres", ok: clave.length >= 6 },
    { texto: "Una mayúscula", ok: /[A-Z]/.test(clave) },
    { texto: "Un número", ok: /\d/.test(clave) },
    { texto: "La confirmación coincide", ok: clave.length > 0 && clave === confirmar }
  ];
}

export default function Ingreso({ onEntrar, onVolver }) {
  const [modo, setModo] = useState("login");
  const [correo, setCorreo] = useState("");
  const [clave, setClave] = useState("");
  const [cuenta, setCuenta] = useState(vacio);
  const [error, setError] = useState("");

  async function entrar(evento) {
    evento.preventDefault();
    setError("");
    try {
      const token = await api("/api/auth/login", {
        method: "POST",
        body: JSON.stringify({ correo: correo.trim(), clave })
      });
      sessionStorage.setItem("barbersleoToken", token.token);
      const perfil = await api("/api/auth/perfil");
      onEntrar(guardarSesion(token.token, perfil));
    } catch (e) {
      setError(e.message === "No se pudo completar la operación." ? "Correo o contraseña incorrectos." : e.message);
    }
  }

  async function registrar(evento) {
    evento.preventDefault();
    setError("");
    const pais = paisDe(cuenta.pais);
    if (cuenta.telefono.length !== pais.digitos) {
      setError(`El teléfono de ${pais.nombre} tiene ${pais.digitos} números.`);
      return;
    }
    if (reglasDe(cuenta.clave, cuenta.confirmar).some((regla) => !regla.ok))
      return;
    const datos = {
      nombre: cuenta.nombre.trim(),
      telefono: armarTelefono(cuenta.pais, cuenta.telefono),
      correo: cuenta.correo.trim(),
      clave: cuenta.clave
    };
    try {
      await api("/api/auth/registro", { method: "POST", body: JSON.stringify(datos) });
      const token = await api("/api/auth/login", {
        method: "POST",
        body: JSON.stringify({ correo: datos.correo, clave: datos.clave })
      });
      sessionStorage.setItem("barbersleoToken", token.token);
      const perfil = await api("/api/auth/perfil");
      onEntrar(guardarSesion(token.token, perfil));
    } catch (e) {
      setError(e.message);
    }
  }

  return (
    <section className="ingreso">
      <div className="portada">
        <p className="monograma">BL</p>
        <h1>Barbers Leo</h1>
        <p className="portada-texto">Sillón reservado, corte a tu hora y barberos con agenda propia.</p>
        <button type="button" className="fantasma" onClick={onVolver}>Volver al inicio</button>
      </div>
      <div className="panel-ingreso">
        {modo === "login" ? (
          <form className="tarjeta estrecha" onSubmit={entrar}>
            <p className="sobre">Ingreso</p>
            <h2>Tu próxima cita empieza aquí</h2>
            <label>Correo<input type="email" value={correo} onChange={(e) => setCorreo(e.target.value)} required autoComplete="username" /></label>
            <label>Contraseña<input type="password" value={clave} onChange={(e) => setClave(e.target.value)} required autoComplete="current-password" /></label>
            {error && <p className="error">{error}</p>}
            <button type="submit">Entrar</button>
            <button type="button" className="texto" onClick={() => { setModo("registro"); setError(""); }}>Crear cuenta</button>
          </form>
        ) : (
          <form className="tarjeta estrecha" onSubmit={registrar}>
            <p className="sobre">Cuenta nueva</p>
            <h2>Reserva como cliente</h2>
            <label>Nombre<input value={cuenta.nombre} onChange={(e) => setCuenta({ ...cuenta, nombre: e.target.value })} required minLength={2} maxLength={100} /></label>
            <Telefono codigo={cuenta.pais} numero={cuenta.telefono} onCambio={(pais, telefono) => setCuenta({ ...cuenta, pais, telefono })} />
            <label>Correo<input type="email" value={cuenta.correo} onChange={(e) => setCuenta({ ...cuenta, correo: e.target.value })} required maxLength={120} /></label>
            <label>Contraseña<input type="password" value={cuenta.clave} onChange={(e) => setCuenta({ ...cuenta, clave: e.target.value })} required maxLength={100} autoComplete="new-password" /></label>
            <label>Confirmar contraseña<input type="password" value={cuenta.confirmar} onChange={(e) => setCuenta({ ...cuenta, confirmar: e.target.value })} required maxLength={100} autoComplete="new-password" /></label>
            <ul className="requisitos">
              {reglasDe(cuenta.clave, cuenta.confirmar).map((regla) => (
                <li key={regla.texto} className={regla.ok ? "cumplido" : ""}>{regla.texto}</li>
              ))}
            </ul>
            {error && <p className="error">{error}</p>}
            <button type="submit" disabled={reglasDe(cuenta.clave, cuenta.confirmar).some((regla) => !regla.ok)}>Registrarme</button>
            <button type="button" className="texto" onClick={() => { setModo("login"); setError(""); }}>Ya tengo cuenta</button>
          </form>
        )}
      </div>
    </section>
  );
}
