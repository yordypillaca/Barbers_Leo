import { useEffect, useState } from "react";
import { api, avisar, dinero, fechaInput, fechaTexto } from "../api";
import Paginacion, { cortar, paginasDe } from "../componentes/Paginacion";

const vacia = { clienteId: "", estilistaId: "", fechaHora: "", servicioId: "" };

export default function Citas({ rol, servicioInicial, servicioNombre, onServicioListo }) {
  const recepcion = rol === "Recepcionista";
  const cliente = rol === "Cliente";
  const puedeReservar = recepcion || cliente;
  const [citas, setCitas] = useState([]);
  const [clientes, setClientes] = useState([]);
  const [estilistas, setEstilistas] = useState([]);
  const [servicios, setServicios] = useState([]);
  const [form, setForm] = useState(vacia);
  const [citaId, setCitaId] = useState(null);
  const [pagina, setPagina] = useState(1);
  const [error, setError] = useState("");
  const [filtro, setFiltro] = useState({ estado: "", desde: "", hasta: "", clienteId: "", estilistaId: "" });

  async function cargar() {
    if (puedeReservar) {
      if (recepcion)
        setClientes(await api("/api/clientes"));
      setEstilistas(await api("/api/estilistas"));
      const lista = await api("/api/servicios");
      setServicios(lista.filter((s) => s.activo));
    }
    const citasLista = await api("/api/citas");
    setCitas(citasLista);
    return citasLista;
  }

  useEffect(() => {
    cargar().catch((e) => setError(e.message));
  }, [rol]);

  useEffect(() => {
    if (!servicioInicial)
      return;
    setCitaId(null);
    setError("");
    setForm({ ...vacia, servicioId: String(servicioInicial) });
    const nombre = servicioNombre || "El servicio";
    avisar(`${nombre} quedó elegido. Completa el barbero y la hora para reservar.`);
    onServicioListo();
  }, [servicioInicial]);

  function filtrarCampo(campo, valor) {
    setFiltro((actual) => ({ ...actual, [campo]: valor }));
    setPagina(1);
  }

  function cambiar(campo, valor) {
    setForm((actual) => ({ ...actual, [campo]: valor }));
  }

  function limpiar() {
    setCitaId(null);
    setForm(vacia);
    setError("");
  }

  async function guardar(evento) {
    evento.preventDefault();
    setError("");
    const cuerpo = {
      clienteId: recepcion ? Number(form.clienteId) : 0,
      estilistaId: Number(form.estilistaId),
      fechaHora: form.fechaHora,
      servicioId: Number(form.servicioId)
    };
    try {
      const editando = Boolean(citaId);
      if (editando)
        await api(`/api/citas/${citaId}`, { method: "PUT", body: JSON.stringify(cuerpo) });
      else
        await api("/api/citas", { method: "POST", body: JSON.stringify(cuerpo) });
      limpiar();
      const lista = await cargar();
      setPagina(editando ? pagina : paginasDe(lista.length));
      avisar(editando ? "La cita se actualizó." : "La cita quedó reservada.");
    } catch (e) {
      setError(e.message);
    }
  }

  async function accion(tipo, id) {
    setError("");
    try {
      if (tipo === "eliminar") {
        if (!confirm("¿Eliminar la cita?"))
          return;
        await api(`/api/citas/${id}`, { method: "DELETE" });
        avisar("La cita se eliminó.");
      }
      if (tipo === "pagar") {
        await api(`/api/citas/${id}/pagar`, { method: "POST" });
        avisar("El cobro quedó registrado.");
      }
      if (tipo === "atender") {
        await api(`/api/citas/${id}/atender`, { method: "POST" });
        avisar("La cita quedó atendida.");
      }
      if (tipo === "faltar") {
        await api(`/api/citas/${id}/no-asistio`, { method: "POST" });
        avisar("La cita quedó como no asistida.");
      }
      if (tipo === "editar") {
        const cita = citas.find((c) => c.id === id);
        setCitaId(id);
        setForm({
          clienteId: String(cita.clienteId),
          estilistaId: String(cita.estilistaId),
          fechaHora: fechaInput(cita.fechaHora),
          servicioId: String(cita.servicioId)
        });
        return;
      }
      limpiar();
      await cargar();
    } catch (e) {
      setError(e.message);
    }
  }

  const visibles = citas.filter((cita) => {
    const fecha = String(cita.fechaHora).slice(0, 10);
    if (filtro.estado && cita.estado !== filtro.estado)
      return false;
    if (filtro.clienteId && String(cita.clienteId) !== filtro.clienteId)
      return false;
    if (filtro.estilistaId && String(cita.estilistaId) !== filtro.estilistaId)
      return false;
    if (filtro.desde && fecha < filtro.desde)
      return false;
    if (filtro.hasta && fecha > filtro.hasta)
      return false;
    return true;
  });

  return (
    <section className="panel-fijo">
      <div className="zona-fija">
      <header className="cabecera">
        <div>
          <p className="sobre">Agenda</p>
          <h1>Citas</h1>
          <p className="bajada">{cliente ? "Reserva tu hora con el barbero." : recepcion ? "Registra y cobra las citas del local." : "Revisa las citas de tu agenda."}</p>
        </div>
      </header>
      {puedeReservar && (
        <form className="tarjeta" onSubmit={guardar}>
          <h2>{citaId ? "Editar cita" : "Nueva cita"}</h2>
          <div className="grilla">
            {recepcion && (
              <label>Cliente
                <select value={form.clienteId} onChange={(e) => cambiar("clienteId", e.target.value)} required>
                  <option value="">Elegir</option>
                  {clientes.map((c) => <option key={c.id} value={c.id}>{c.nombre}</option>)}
                </select>
              </label>
            )}
            <label>Estilista
              <select value={form.estilistaId} onChange={(e) => cambiar("estilistaId", e.target.value)} required>
                <option value="">Elegir</option>
                {estilistas.map((e) => <option key={e.id} value={e.id}>{e.nombre}</option>)}
              </select>
            </label>
            <label>Fecha y hora<input type="datetime-local" value={form.fechaHora} onChange={(e) => cambiar("fechaHora", e.target.value)} required /></label>
            <label>Servicio
              <select value={form.servicioId} onChange={(e) => cambiar("servicioId", e.target.value)} required>
                <option value="">Elegir</option>
                {servicios.map((s) => (
                  <option key={s.id} value={s.id}>{s.nombre} · S/ {Number(s.precio).toFixed(0)} · {s.duracionMinutos} min</option>
                ))}
              </select>
            </label>
          </div>
          {error && <p className="error">{error}</p>}
          <div className="acciones">
            <button type="submit">{citaId ? "Actualizar" : "Reservar"}</button>
            {citaId && <button type="button" className="secundario" onClick={limpiar}>Cancelar</button>}
          </div>
        </form>
      )}
      {!puedeReservar && error && <p className="error">{error}</p>}
      <div className="filtros">
        <label>Estado
          <select value={filtro.estado} onChange={(e) => filtrarCampo("estado", e.target.value)}>
            <option value="">Todos</option>
            <option>Reservada</option>
            <option>Atendida</option>
            <option>No asistió</option>
          </select>
        </label>
        {recepcion && (
          <label>Cliente
            <select value={filtro.clienteId} onChange={(e) => filtrarCampo("clienteId", e.target.value)}>
              <option value="">Todos</option>
              {clientes.map((c) => <option key={c.id} value={c.id}>{c.nombre}</option>)}
            </select>
          </label>
        )}
        {recepcion && (
          <label>Estilista
            <select value={filtro.estilistaId} onChange={(e) => filtrarCampo("estilistaId", e.target.value)}>
              <option value="">Todos</option>
              {estilistas.map((e) => <option key={e.id} value={e.id}>{e.nombre}</option>)}
            </select>
          </label>
        )}
        <label>Desde<input type="date" value={filtro.desde} onChange={(e) => filtrarCampo("desde", e.target.value)} /></label>
        <label>Hasta<input type="date" value={filtro.hasta} onChange={(e) => filtrarCampo("hasta", e.target.value)} /></label>
        <button type="button" className="secundario" onClick={() => { setFiltro({ estado: "", desde: "", hasta: "", clienteId: "", estilistaId: "" }); setPagina(1); }}>Limpiar</button>
      </div>
      </div>
      <div className="zona-lista">
      <div className="lista">
        {cortar(visibles, pagina).items.map((cita) => {
          const editable = puedeReservar && cita.estado === "Reservada" && cita.pago === "Pendiente";
          const puedeFaltar = (recepcion || rol === "Estilista") && editable && new Date(cita.fechaHora).getTime() <= Date.now();
          const estadoClase = cita.estado === "No asistió" ? "no-asistio" : cita.estado.toLowerCase();
          return (
            <article key={cita.id} className="cita">
              <div className="hora">
                <strong>{fechaTexto(cita.fechaHora)}</strong>
                <span>{cita.duracionMinutos} min</span>
              </div>
              <div>
                <h3>{cita.servicio}</h3>
                <p>{cita.clienteNombre} · {cita.estilistaNombre}</p>
              </div>
              <div className="meta">
                <span className={`pastilla ${estadoClase}`}>{cita.estado}</span>
                <span className={`pastilla ${cita.pago.toLowerCase()}`}>{cita.pago}</span>
                <strong>{dinero(cita.precio)}</strong>
              </div>
              <div className="fila-acciones">
                {editable
                  ? <button type="button" onClick={() => accion("editar", cita.id)}>Editar</button>
                  : rol === "Estilista" && cita.estado === "Reservada"
                    ? <button type="button" onClick={() => accion("atender", cita.id)}>Atender</button>
                    : <span />}
                {recepcion && cita.pago === "Pendiente" && cita.estado !== "No asistió"
                  ? <button type="button" onClick={() => accion("pagar", cita.id)}>Cobrar</button>
                  : <span />}
                {editable
                  ? <button type="button" className="secundario" onClick={() => accion("eliminar", cita.id)}>Eliminar</button>
                  : <span />}
                {puedeFaltar
                  ? <button type="button" className="secundario" onClick={() => accion("faltar", cita.id)}>No asistió</button>
                  : <span />}
              </div>
            </article>
          );
        })}
        {visibles.length === 0 && <p className="vacio">{citas.length === 0 ? (recepcion ? "No hay citas en la agenda." : "No tienes citas.") : "No hay citas con ese filtro."}</p>}
      </div>
      {visibles.length > 0 && <Paginacion pagina={cortar(visibles, pagina).actual} total={cortar(visibles, pagina).total} onCambio={setPagina} />}
      </div>
    </section>
  );
}
