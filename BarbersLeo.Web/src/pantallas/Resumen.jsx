import { useEffect, useState } from "react";
import { api, dinero, fechaTexto } from "../api";

function diaCorto(fecha) {
  if (!fecha)
    return "…";
  return new Date(`${fecha}T12:00:00`).toLocaleDateString("es-PE", { day: "2-digit", month: "short" }).replaceAll(".", "").trim();
}

function fechaLocal(dias) {
  const fecha = new Date();
  fecha.setDate(fecha.getDate() + dias);
  const mes = String(fecha.getMonth() + 1).padStart(2, "0");
  const dia = String(fecha.getDate()).padStart(2, "0");
  return `${fecha.getFullYear()}-${mes}-${dia}`;
}

export default function Resumen({ rol }) {
  const cliente = rol === "Cliente";
  const [dias, setDias] = useState([]);
  const [citas, setCitas] = useState([]);
  const [desde, setDesde] = useState(() => fechaLocal(-3));
  const [hasta, setHasta] = useState(() => fechaLocal(4));
  const [error, setError] = useState("");

  useEffect(() => {
    if (cliente) {
      api("/api/citas")
        .then(setCitas)
        .catch((e) => setError(e.message));
      return;
    }
    if (desde > hasta) {
      setError("La fecha inicial no puede ser posterior a la final.");
      return;
    }
    setError("");
    Promise.all([
      api(`/api/citas/resumen?desde=${desde}&hasta=${hasta}`),
      api("/api/citas")
    ])
      .then(([semana, agenda]) => {
        setDias(semana);
        setCitas(agenda);
      })
      .catch((e) => setError(e.message));
  }, [cliente, desde, hasta]);

  if (cliente) {
    const historial = [...citas].sort((a, b) => String(b.fechaHora).localeCompare(String(a.fechaHora)));
    return (
      <section>
        <header className="cabecera">
          <div>
            <p className="sobre">Cliente</p>
            <h1>Historial</h1>
            <p className="bajada">Tus citas, de la más reciente a la más antigua.</p>
          </div>
        </header>
        {error && <p className="error">{error}</p>}
        <div className="tabla-wrap">
          <table>
            <thead>
              <tr>
                <th>Fecha</th>
                <th>Barbero</th>
                <th>Servicio</th>
                <th>Estado</th>
                <th>Pago</th>
                <th>Precio</th>
              </tr>
            </thead>
            <tbody>
              {historial.map((cita) => (
                <tr key={cita.id}>
                  <td data-label="Fecha">{fechaTexto(cita.fechaHora)}</td>
                  <td data-label="Barbero">{cita.estilistaNombre}</td>
                  <td data-label="Servicio">{cita.servicio}</td>
                  <td data-label="Estado">{cita.estado}</td>
                  <td data-label="Pago">{cita.pago}</td>
                  <td data-label="Precio">{dinero(cita.precio)}</td>
                </tr>
              ))}
            </tbody>
          </table>
          {historial.length === 0 && !error && <p className="vacio">Todavía no tienes citas.</p>}
        </div>
      </section>
    );
  }

  const historial = citas
    .filter((cita) => {
      const fecha = String(cita.fechaHora).slice(0, 10);
      return fecha >= desde && fecha <= hasta;
    })
    .sort((a, b) => String(a.fechaHora).localeCompare(String(b.fechaHora)));
  const cobrado = dias.reduce((suma, dia) => suma + Number(dia.cobrado), 0);
  const pendiente = historial
    .filter((cita) => cita.pago === "Pendiente" && cita.estado !== "No asistió")
    .reduce((suma, cita) => suma + Number(cita.precio), 0);
  const faltas = historial.filter((cita) => cita.estado === "No asistió").length;
  const maximo = Math.max(...dias.map((d) => d.cantidad), 1);

  return (
    <section>
      <header className="cabecera">
        <div>
          <p className="sobre">Semana</p>
          <h1>Resumen</h1>
          <p className="bajada">{rol === "Recepcionista" ? "Citas del local" : "Tus citas"} del {diaCorto(desde)} al {diaCorto(hasta)}.</p>
        </div>
      </header>
      <div className="filtros">
        <label>Desde<input type="date" value={desde} onChange={(e) => setDesde(e.target.value)} /></label>
        <label>Hasta<input type="date" value={hasta} onChange={(e) => setHasta(e.target.value)} /></label>
        <button type="button" className="secundario" onClick={() => { setDesde(fechaLocal(-3)); setHasta(fechaLocal(4)); }}>Limpiar</button>
      </div>
      {error && <p className="error">{error}</p>}
      <div className="totales">
        <article><span>Citas</span><strong>{historial.length}</strong></article>
        <article><span>Cobrado</span><strong>{dinero(cobrado)}</strong></article>
        <article><span>Pendiente</span><strong>{dinero(pendiente)}</strong></article>
        <article><span>No asistió</span><strong>{faltas}</strong></article>
      </div>
      <div className="tarjeta">
        <h2>Citas por día</h2>
        <div className="barras">
          {dias.map((dia) => (
            <div key={dia.fecha} className="barra-dia">
              <span>{dia.cantidad}</span>
              <div className="columna" style={{ height: `${Math.max((dia.cantidad / maximo) * 140, dia.cantidad ? 8 : 4)}px` }} />
              <small>{String(dia.fecha).slice(5)}</small>
              <em>{dinero(dia.cobrado)}</em>
            </div>
          ))}
        </div>
      </div>
      <div className="tabla-wrap">
        <table>
          <thead>
            <tr>
              <th>Fecha</th>
              <th>Cliente</th>
              <th>Estilista</th>
              <th>Servicio</th>
              <th>Estado</th>
              <th>Pago</th>
              <th>Precio</th>
            </tr>
          </thead>
          <tbody>
            {historial.map((cita) => (
              <tr key={cita.id}>
                <td data-label="Fecha">{fechaTexto(cita.fechaHora)}</td>
                <td data-label="Cliente">{cita.clienteNombre}</td>
                <td data-label="Estilista">{cita.estilistaNombre}</td>
                <td data-label="Servicio">{cita.servicio}</td>
                <td data-label="Estado">{cita.estado}</td>
                <td data-label="Pago">{cita.pago}</td>
                <td data-label="Precio">{dinero(cita.precio)}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {historial.length === 0 && !error && <p className="vacio">{rol === "Recepcionista" ? "No hay citas en estos días." : "No tienes citas en estos días."}</p>}
      </div>
    </section>
  );
}
