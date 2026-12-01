import { useEffect, useState } from "react";
import { api, avisar } from "../api";
import Paginacion, { cortar } from "../componentes/Paginacion";

export default function Especialidades() {
  const [especialidades, setEspecialidades] = useState([]);
  const [estilistas, setEstilistas] = useState([]);
  const [nombre, setNombre] = useState("");
  const [id, setId] = useState(null);
  const [pagina, setPagina] = useState(1);
  const [error, setError] = useState("");

  async function cargar() {
    const [opciones, equipo] = await Promise.all([api("/api/especialidades"), api("/api/estilistas")]);
    setEspecialidades(opciones);
    setEstilistas(equipo);
  }

  useEffect(() => {
    cargar().catch((e) => setError(e.message));
  }, []);

  function limpiar() {
    setId(null);
    setNombre("");
    setError("");
  }

  async function guardar(evento) {
    evento.preventDefault();
    setError("");
    const cuerpo = { nombre: nombre.trim() };
    try {
      const editando = Boolean(id);
      if (editando)
        await api(`/api/especialidades/${id}`, { method: "PUT", body: JSON.stringify(cuerpo) });
      else
        await api("/api/especialidades", { method: "POST", body: JSON.stringify(cuerpo) });
      limpiar();
      await cargar();
      avisar(editando ? "La especialidad se actualizó." : "La especialidad se guardó.");
    } catch (e) {
      setError(e.message);
    }
  }

  async function eliminar(especialidadId) {
    if (!confirm("¿Eliminar la especialidad?"))
      return;
    setError("");
    try {
      await api(`/api/especialidades/${especialidadId}`, { method: "DELETE" });
      limpiar();
      await cargar();
      avisar("La especialidad se eliminó.");
    } catch (e) {
      setError(e.message);
    }
  }

  const paginaActual = cortar(especialidades, pagina);

  return (
    <section className="panel-fijo">
      <header className="cabecera">
        <div>
          <p className="sobre">Recepción</p>
          <h1>Especialidades</h1>
          <p className="bajada">Agrega las especialidades que puede tener un barbero.</p>
        </div>
      </header>
      <div className="ficha-especialidades">
        <form className="tarjeta" onSubmit={guardar}>
          <h2>{id ? "Editar especialidad" : "Nueva especialidad"}</h2>
          <label>Nombre
            <input value={nombre} onChange={(e) => setNombre(e.target.value)} required minLength={2} maxLength={40} />
          </label>
          {error && <p className="error">{error}</p>}
          <div className="acciones">
            <button type="submit">{id ? "Actualizar" : "Guardar"}</button>
            {id && <button type="button" className="secundario" onClick={limpiar}>Cancelar</button>}
          </div>
        </form>
        <div className="zona-lista">
          <div className="tabla-wrap">
            <table>
              <thead>
                <tr><th>Nombre</th><th>Estilistas</th><th></th></tr>
              </thead>
              <tbody>
                {paginaActual.items.map((especialidad) => {
                  const quienes = estilistas.filter((estilista) => estilista.especialidad === especialidad.nombre);
                  return (
                    <tr key={especialidad.id}>
                      <td data-label="Nombre">{especialidad.nombre}</td>
                      <td data-label="Estilistas">{quienes.length === 0 ? "Sin estilistas" : quienes.map((estilista) => estilista.nombre).join(", ")}</td>
                      <td className="celda-acciones">
                        <div className="fila-acciones">
                          <button type="button" onClick={() => { setId(especialidad.id); setNombre(especialidad.nombre); setError(""); }}>Editar</button>
                          <button type="button" className="secundario" disabled={quienes.length > 0} onClick={() => eliminar(especialidad.id)}>Eliminar</button>
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
          {especialidades.length === 0 && <p className="vacio">Todavía no hay especialidades.</p>}
          <Paginacion pagina={paginaActual.actual} total={paginaActual.total} onCambio={setPagina} />
        </div>
      </div>
    </section>
  );
}
