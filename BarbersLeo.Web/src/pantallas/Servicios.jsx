import { useEffect, useState } from "react";
import { api, avisar, dinero, subir } from "../api";

const vacio = { nombre: "", descripcion: "", precio: "", duracionMinutos: "", activo: true, imagen: "" };

export default function Servicios() {
  const [servicios, setServicios] = useState([]);
  const [form, setForm] = useState(vacio);
  const [archivo, setArchivo] = useState(null);
  const [id, setId] = useState(null);
  const [error, setError] = useState("");
  const [busqueda, setBusqueda] = useState("");
  const [estado, setEstado] = useState("");

  async function cargar() {
    setServicios(await api("/api/servicios"));
  }

  useEffect(() => {
    cargar().catch((e) => setError(e.message));
  }, []);

  function limpiar() {
    setId(null);
    setForm(vacio);
    setArchivo(null);
    setError("");
  }

  async function guardar(evento) {
    evento.preventDefault();
    setError("");
    const cuerpo = {
      nombre: form.nombre.trim(),
      descripcion: form.descripcion.trim(),
      precio: Number(form.precio),
      duracionMinutos: Number(form.duracionMinutos),
      activo: Boolean(form.activo)
    };
    try {
      const editando = Boolean(id);
      const guardado = editando
        ? await api(`/api/servicios/${id}`, { method: "PUT", body: JSON.stringify(cuerpo) })
        : await api("/api/servicios", { method: "POST", body: JSON.stringify(cuerpo) });
      const destino = id || guardado.id;
      if (archivo)
        await subir(`/api/servicios/${destino}/imagen`, archivo);
      limpiar();
      await cargar();
      avisar(editando ? "El servicio se actualizó." : "El servicio se guardó.");
    } catch (e) {
      setError(e.message);
    }
  }

  async function eliminar(servicioId) {
    if (!confirm("¿Eliminar el servicio?"))
      return;
    setError("");
    try {
      await api(`/api/servicios/${servicioId}`, { method: "DELETE" });
      limpiar();
      await cargar();
      avisar("El servicio se eliminó.");
    } catch (e) {
      setError(e.message);
    }
  }

  const texto = busqueda.trim().toLowerCase();
  const visibles = servicios.filter((servicio) => {
    const nombre = servicio.nombre.toLowerCase().includes(texto);
    const activo = estado === "" || (estado === "activo" ? servicio.activo : !servicio.activo);
    return nombre && activo;
  });

  return (
    <section className="panel-fijo">
      <div className="zona-fija">
      <header className="cabecera">
        <div>
          <p className="sobre">Recepción</p>
          <h1>Servicios</h1>
          <p className="bajada">Actualiza el precio, la duración y la foto de cada servicio.</p>
        </div>
      </header>
      <form className="tarjeta" onSubmit={guardar}>
        <h2>{id ? "Editar servicio" : "Nuevo servicio"}</h2>
        <div className="grilla">
          <label>Nombre<input value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} required minLength={2} maxLength={40} /></label>
          <label>Descripción<input value={form.descripcion || ""} maxLength={240} onChange={(e) => setForm({ ...form, descripcion: e.target.value })} /></label>
          <label>Precio<input type="number" min="1" max="500" step="0.01" value={form.precio} onChange={(e) => setForm({ ...form, precio: e.target.value })} required /></label>
          <label>Duración (min)<input type="number" min="10" max="240" value={form.duracionMinutos} onChange={(e) => setForm({ ...form, duracionMinutos: e.target.value })} required /></label>
          <label className="check">Activo<input type="checkbox" checked={form.activo} onChange={(e) => setForm({ ...form, activo: e.target.checked })} /></label>
          <label>Foto<input type="file" accept="image/jpeg,image/png,image/webp" onChange={(e) => setArchivo(e.target.files?.[0] || null)} /></label>
        </div>
        {(archivo || form.imagen) && (
          <img className="miniatura" alt="" src={archivo ? URL.createObjectURL(archivo) : form.imagen} />
        )}
        {error && <p className="error">{error}</p>}
        <div className="acciones">
          <button type="submit">{id ? "Actualizar" : "Guardar"}</button>
          {id && <button type="button" className="secundario" onClick={limpiar}>Cancelar</button>}
        </div>
      </form>
      <div className="filtros">
        <label className="buscador">Buscar
          <input value={busqueda} onChange={(e) => setBusqueda(e.target.value)} placeholder="Nombre" />
        </label>
        <label>Estado
          <select value={estado} onChange={(e) => setEstado(e.target.value)}>
            <option value="">Todos</option>
            <option value="activo">Activos</option>
            <option value="inactivo">Inactivos</option>
          </select>
        </label>
        <button type="button" className="secundario" onClick={() => { setBusqueda(""); setEstado(""); }}>Limpiar</button>
      </div>
      </div>
      <div className="zona-lista">
      <div className="carta">
        {visibles.map((servicio) => (
          <article key={servicio.id} className={servicio.activo ? "servicio" : "servicio apagado"}>
            {servicio.imagen && <img className="miniatura" src={servicio.imagen} alt="" />}
            <div>
              <h3>{servicio.nombre}</h3>
              <p>{servicio.descripcion || `${servicio.duracionMinutos} min`} · {servicio.activo ? "Activo" : "Inactivo"}</p>
            </div>
            <strong>{dinero(servicio.precio)}</strong>
            <div className="fila-acciones">
              <button type="button" onClick={() => { setId(servicio.id); setArchivo(null); setForm({ ...servicio, descripcion: servicio.descripcion || "" }); }}>Editar</button>
              <button type="button" className="secundario" onClick={() => eliminar(servicio.id)}>Eliminar</button>
            </div>
          </article>
        ))}
      </div>
      {visibles.length === 0 && <p className="vacio">No hay servicios con ese filtro.</p>}
      </div>
    </section>
  );
}
