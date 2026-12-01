import { useEffect, useState } from "react";
import { api, avisar } from "../api";
import Paginacion, { cortar } from "../componentes/Paginacion";
import Telefono, { armarTelefono, paisDe, partirTelefono } from "../componentes/Telefono";

const vacio = { nombre: "", pais: "51", telefono: "", correo: "" };

export default function Clientes() {
  const [clientes, setClientes] = useState([]);
  const [form, setForm] = useState(vacio);
  const [id, setId] = useState(null);
  const [pagina, setPagina] = useState(1);
  const [busqueda, setBusqueda] = useState("");
  const [error, setError] = useState("");

  async function cargar() {
    setClientes(await api("/api/clientes"));
  }

  useEffect(() => {
    cargar().catch((e) => setError(e.message));
  }, []);

  function limpiar() {
    setId(null);
    setForm(vacio);
    setError("");
  }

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
      const editando = Boolean(id);
      if (editando)
        await api(`/api/clientes/${id}`, { method: "PUT", body: JSON.stringify(cuerpo) });
      else
        await api("/api/clientes", { method: "POST", body: JSON.stringify(cuerpo) });
      limpiar();
      await cargar();
      avisar(editando ? "El cliente se actualizó." : "El cliente se guardó.");
    } catch (e) {
      setError(e.message);
    }
  }

  async function eliminar(clienteId) {
    if (!confirm("¿Eliminar el cliente?"))
      return;
    setError("");
    try {
      await api(`/api/clientes/${clienteId}`, { method: "DELETE" });
      limpiar();
      await cargar();
      avisar("El cliente se eliminó.");
    } catch (e) {
      setError(e.message);
    }
  }

  const texto = busqueda.trim().toLowerCase();
  const visibles = clientes.filter((cliente) => cliente.nombre.toLowerCase().includes(texto));
  const paginaActual = cortar(visibles, pagina);

  return (
    <section className="panel-fijo">
      <div className="zona-fija">
      <header className="cabecera">
        <div>
          <p className="sobre">Recepción</p>
          <h1>Clientes</h1>
          <p className="bajada">Registra a quien reserva en el local.</p>
        </div>
      </header>
      <form className="tarjeta" onSubmit={guardar}>
        <h2>{id ? "Editar cliente" : "Nuevo cliente"}</h2>
        <div className="grilla">
          <label>Nombre<input value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} required minLength={2} maxLength={100} /></label>
          <div className="telefono-campo">
            <Telefono codigo={form.pais} numero={form.telefono} onCambio={(pais, telefono) => setForm({ ...form, pais, telefono })} />
          </div>
          <label>Correo<input type="email" value={form.correo} onChange={(e) => setForm({ ...form, correo: e.target.value })} required maxLength={120} /></label>
        </div>
        {error && <p className="error">{error}</p>}
        <div className="acciones">
          <button type="submit">{id ? "Actualizar" : "Guardar"}</button>
          {id && <button type="button" className="secundario" onClick={limpiar}>Cancelar</button>}
        </div>
      </form>
      <div className="filtros">
        <label className="buscador">Buscar
          <input value={busqueda} onChange={(e) => { setBusqueda(e.target.value); setPagina(1); }} placeholder="Nombre" />
        </label>
        <button type="button" className="secundario" onClick={() => { setBusqueda(""); setPagina(1); }}>Limpiar</button>
      </div>
      </div>
      <div className="zona-lista">
      <div className="tabla-wrap">
        <table>
          <thead>
            <tr><th>Nombre</th><th>Teléfono</th><th>Correo</th><th></th></tr>
          </thead>
          <tbody>
            {paginaActual.items.map((cliente) => (
              <tr key={cliente.id}>
                <td data-label="Nombre">{cliente.nombre}</td>
                <td data-label="Teléfono">{cliente.telefono}</td>
                <td data-label="Correo">{cliente.correo}</td>
                <td className="celda-acciones">
                  <div className="fila-acciones">
                    <button type="button" onClick={() => { const tel = partirTelefono(cliente.telefono); setId(cliente.id); setForm({ nombre: cliente.nombre, pais: tel.codigo, telefono: tel.numero, correo: cliente.correo }); }}>Editar</button>
                    <button type="button" className="secundario" onClick={() => eliminar(cliente.id)}>Eliminar</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {visibles.length === 0 && <p className="vacio">{clientes.length === 0 ? "No hay clientes." : "No hay clientes con esa búsqueda."}</p>}
      <Paginacion pagina={paginaActual.actual} total={paginaActual.total} onCambio={setPagina} />
      </div>
    </section>
  );
}
