import { useEffect, useState } from "react";
import { api, avisar } from "../api";
import Telefono, { armarTelefono, paisDe, partirTelefono } from "../componentes/Telefono";

export default function Cuenta({ onCorreo }) {
  const [form, setForm] = useState({ nombre: "", pais: "51", telefono: "", correo: "" });
  const [error, setError] = useState("");

  useEffect(() => {
    api("/api/clientes/mio")
      .then((cuenta) => {
        const tel = partirTelefono(cuenta.telefono);
        setForm({ nombre: cuenta.nombre, pais: tel.codigo, telefono: tel.numero, correo: cuenta.correo });
      })
      .catch((e) => setError(e.message));
  }, []);

  async function guardar(evento) {
    evento.preventDefault();
    setError("");
    const pais = paisDe(form.pais);
    if (form.telefono.length !== pais.digitos) {
      setError(`El teléfono de ${pais.nombre} tiene ${pais.digitos} números.`);
      return;
    }
    const cuerpo = {
      nombre: form.nombre.trim(),
      telefono: armarTelefono(form.pais, form.telefono),
      correo: form.correo.trim()
    };
    try {
      await api("/api/clientes/mio", { method: "PUT", body: JSON.stringify(cuerpo) });
      onCorreo(cuerpo.correo);
      avisar("Los datos de la cuenta se guardaron.");
    } catch (e) {
      setError(e.message);
    }
  }

  return (
    <section>
      <header className="cabecera">
        <div>
          <p className="sobre">Cliente</p>
          <h1>Mi cuenta</h1>
          <p className="bajada">Actualiza tu nombre, teléfono y correo.</p>
        </div>
      </header>
      <form className="tarjeta estrecha" onSubmit={guardar}>
        <label>Nombre<input value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} required minLength={2} maxLength={100} /></label>
        <Telefono codigo={form.pais} numero={form.telefono} onCambio={(pais, telefono) => setForm({ ...form, pais, telefono })} />
        <label>Correo<input type="email" value={form.correo} onChange={(e) => setForm({ ...form, correo: e.target.value })} required maxLength={120} /></label>
        {error && <p className="error">{error}</p>}
        <button type="submit">Guardar</button>
      </form>
    </section>
  );
}
