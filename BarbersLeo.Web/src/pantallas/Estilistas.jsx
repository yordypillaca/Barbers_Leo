import { useEffect, useState } from "react";
import { api, avisar, diasSemana, subir } from "../api";
import Paginacion, { cortar } from "../componentes/Paginacion";

function horarioBase(lista) {
  return diasSemana.map((nombre, indice) => {
    const dia = indice + 1;
    const horario = (lista || []).find((h) => h.diaSemana === dia);
    return {
      dia,
      nombre,
      activo: lista ? Boolean(horario) : dia < 7,
      inicio: horario ? String(horario.horaInicio).slice(0, 5) : "09:00",
      fin: horario ? String(horario.horaFin).slice(0, 5) : "19:00"
    };
  });
}

const vacio = { nombre: "", especialidad: "", correo: "", clave: "" };

export default function Estilistas() {
  const [estilistas, setEstilistas] = useState([]);
  const [especialidades, setEspecialidades] = useState([]);
  const [form, setForm] = useState(vacio);
  const [horarios, setHorarios] = useState(horarioBase(null));
  const [archivo, setArchivo] = useState(null);
  const [id, setId] = useState(null);
  const [pagina, setPagina] = useState(1);
  const [busqueda, setBusqueda] = useState("");
  const [filtroEspecialidad, setFiltroEspecialidad] = useState("");
  const [error, setError] = useState("");

  async function cargar() {
    const [lista, opciones] = await Promise.all([api("/api/estilistas"), api("/api/especialidades")]);
    setEstilistas(lista);
    setEspecialidades(opciones);
    return opciones;
  }

  useEffect(() => {
    cargar().catch((e) => setError(e.message));
  }, []);

  function limpiar() {
    setId(null);
    setForm(vacio);
    setHorarios(horarioBase(null));
    setArchivo(null);
    setError("");
  }

  function leerHorarios() {
    return horarios.filter((h) => h.activo).map((h) => ({
      diaSemana: h.dia,
      horaInicio: `${h.inicio}:00`,
      horaFin: `${h.fin}:00`
    }));
  }

  async function guardar(evento) {
    evento.preventDefault();
    setError("");
    try {
      const editando = Boolean(id);
      const cuerpoHorario = { nombre: form.nombre.trim(), especialidad: form.especialidad, horarios: leerHorarios() };
      const guardado = editando
        ? await api(`/api/estilistas/${id}`, { method: "PUT", body: JSON.stringify(cuerpoHorario) })
        : await api("/api/estilistas", {
          method: "POST",
          body: JSON.stringify({ ...cuerpoHorario, correo: form.correo.trim(), clave: form.clave })
        });
      const destino = id || guardado.id;
      if (archivo)
        await subir(`/api/estilistas/${destino}/imagen`, archivo);
      limpiar();
      await cargar();
      avisar(editando ? "El estilista se actualizó." : "El estilista se guardó.");
    } catch (e) {
      setError(e.message);
    }
  }

  async function eliminar(estilistaId) {
    if (!confirm("¿Eliminar el estilista?"))
      return;
    setError("");
    try {
      await api(`/api/estilistas/${estilistaId}`, { method: "DELETE" });
      limpiar();
      await cargar();
      avisar("El estilista se eliminó.");
    } catch (e) {
      setError(e.message);
    }
  }

  function editar(estilista) {
    setId(estilista.id);
    setArchivo(null);
    setForm({ nombre: estilista.nombre, especialidad: estilista.especialidad, correo: "", clave: "", imagen: estilista.imagen });
    setHorarios(horarioBase(estilista.horarios));
  }

  const texto = busqueda.trim().toLowerCase();
  const visibles = estilistas.filter((estilista) =>
    estilista.nombre.toLowerCase().includes(texto) && (!filtroEspecialidad || estilista.especialidad === filtroEspecialidad));
  const paginaActual = cortar(visibles, pagina);

  return (
    <section>
      <header className="cabecera">
        <div>
          <p className="sobre">Recepción</p>
          <h1>Estilistas</h1>
          <p className="bajada">Registra a los barberos, su horario y su especialidad.</p>
        </div>
      </header>
      <form className="tarjeta" onSubmit={guardar}>
        <h2>{id ? "Editar estilista" : "Nuevo estilista"}</h2>
        <div className="ficha-estilista">
          <div>
            <label>Nombre<input value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} required minLength={2} maxLength={100} /></label>
            <label>Especialidad
              <select value={form.especialidad} onChange={(e) => setForm({ ...form, especialidad: e.target.value })} required>
                <option value="">Elegir</option>
                {especialidades.map((especialidad) => (
                  <option key={especialidad.id} value={especialidad.nombre}>{especialidad.nombre}</option>
                ))}
              </select>
            </label>
            {!id && <label>Correo<input type="email" value={form.correo} onChange={(e) => setForm({ ...form, correo: e.target.value })} required maxLength={120} /></label>}
            {!id && <label>Clave<input type="password" value={form.clave} onChange={(e) => setForm({ ...form, clave: e.target.value })} required minLength={6} maxLength={100} /></label>}
            <label>Foto<input type="file" accept="image/jpeg,image/png,image/webp" onChange={(e) => setArchivo(e.target.files?.[0] || null)} /></label>
            {(archivo || form.imagen) && (
              <img className="retrato" alt="" src={archivo ? URL.createObjectURL(archivo) : form.imagen} />
            )}
          </div>
          <div className="tabla-wrap horario-tabla">
          <table>
            <thead>
              <tr><th>Día</th><th>Atiende</th><th>Desde</th><th>Hasta</th></tr>
            </thead>
            <tbody>
              {horarios.map((horario, indice) => (
                <tr key={horario.dia}>
                  <td data-label="Día">{horario.nombre}</td>
                  <td data-label="Atiende">
                    <input
                      type="checkbox"
                      checked={horario.activo}
                      aria-label={`Atiende el ${horario.nombre}`}
                      onChange={(e) => {
                        const copia = [...horarios];
                        copia[indice] = { ...horario, activo: e.target.checked };
                        setHorarios(copia);
                      }}
                    />
                  </td>
                  <td data-label="Desde">
                    <input type="time" value={horario.inicio} aria-label={`Desde ${horario.nombre}`} onChange={(e) => {
                      const copia = [...horarios];
                      copia[indice] = { ...horario, inicio: e.target.value };
                      setHorarios(copia);
                    }} />
                  </td>
                  <td data-label="Hasta">
                    <input type="time" value={horario.fin} aria-label={`Hasta ${horario.nombre}`} onChange={(e) => {
                      const copia = [...horarios];
                      copia[indice] = { ...horario, fin: e.target.value };
                      setHorarios(copia);
                    }} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          </div>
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
        <label>Especialidad
          <select value={filtroEspecialidad} onChange={(e) => { setFiltroEspecialidad(e.target.value); setPagina(1); }}>
            <option value="">Todas</option>
            {especialidades.map((especialidad) => (
              <option key={especialidad.id} value={especialidad.nombre}>{especialidad.nombre}</option>
            ))}
          </select>
        </label>
        <button type="button" className="secundario" onClick={() => { setBusqueda(""); setFiltroEspecialidad(""); setPagina(1); }}>Limpiar</button>
      </div>
      <div className="tabla-wrap">
        <table>
          <thead>
            <tr><th>Nombre</th><th>Especialidad</th><th>Correo</th><th></th></tr>
          </thead>
          <tbody>
            {paginaActual.items.map((estilista) => (
              <tr key={estilista.id}>
                <td data-label="Nombre">{estilista.nombre}</td>
                <td data-label="Especialidad">{estilista.especialidad}</td>
                <td data-label="Correo">{estilista.correo}</td>
                <td className="celda-acciones">
                  <div className="fila-acciones">
                    <button type="button" onClick={() => editar(estilista)}>Editar</button>
                    <button type="button" className="secundario" onClick={() => eliminar(estilista.id)}>Eliminar</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {visibles.length === 0 && <p className="vacio">No hay estilistas con ese filtro.</p>}
      <Paginacion pagina={paginaActual.actual} total={paginaActual.total} onCambio={setPagina} />
    </section>
  );
}
