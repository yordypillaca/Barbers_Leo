import { useEffect, useState } from "react";
import { cerrarSesion, leerSesion, onAviso, onExpirar } from "./api";
import Marco from "./componentes/Marco";
import Sitio from "./componentes/Sitio";
import Ingreso from "./pantallas/Ingreso";
import Citas from "./pantallas/Citas";
import Clientes from "./pantallas/Clientes";
import Estilistas from "./pantallas/Estilistas";
import Especialidades from "./pantallas/Especialidades";
import Servicios from "./pantallas/Servicios";
import Cuenta from "./pantallas/Cuenta";
import Resumen from "./pantallas/Resumen";
import Inicio from "./pantallas/Inicio";
import Carta from "./pantallas/Carta";
import Equipo from "./pantallas/Equipo";

function vistaInicial(rol) {
  if (!rol)
    return "inicio";
  return rol === "Cliente" ? "inicio" : "citas";
}

const vistasAbiertas = ["inicio", "carta", "equipo", "ingreso"];

export default function App() {
  const [sesion, setSesion] = useState(leerSesion);
  const [vista, setVista] = useState(vistaInicial(leerSesion().rol));
  const [servicioElegido, setServicioElegido] = useState(null);
  const [aviso, setAviso] = useState("");

  useEffect(() => {
    onExpirar(() => {
      setSesion({ token: "", rol: "", correo: "" });
      setVista("ingreso");
      setAviso("La sesión expiró. Vuelve a entrar.");
    });
    onAviso(setAviso);
  }, []);

  useEffect(() => {
    if (!aviso)
      return;
    const reloj = setTimeout(() => setAviso(""), 4000);
    return () => clearTimeout(reloj);
  }, [aviso]);

  function ir(nombre, datos) {
    if (datos?.servicioId)
      setServicioElegido({ id: String(datos.servicioId), nombre: datos.servicioNombre || "" });
    else if (nombre !== "citas")
      setServicioElegido(null);
    if (!sesion.token && !vistasAbiertas.includes(nombre)) {
      setVista("ingreso");
      return;
    }
    setVista(nombre);
  }

  function salir() {
    cerrarSesion();
    setSesion({ token: "", rol: "", correo: "" });
    setVista("inicio");
  }

  const pantallas = {
    inicio: <Inicio onIr={ir} />,
    carta: <Carta onIr={ir} />,
    equipo: <Equipo onIr={ir} />,
    ingreso: <Ingreso onVolver={() => setVista("inicio")} onEntrar={(nueva) => {
      setSesion(nueva);
      setVista(nueva.rol === "Cliente" && servicioElegido ? "citas" : vistaInicial(nueva.rol));
    }} />,
    citas: <Citas rol={sesion.rol} servicioInicial={servicioElegido?.id || ""} servicioNombre={servicioElegido?.nombre || ""} onServicioListo={() => setServicioElegido(null)} />,
    clientes: <Clientes />,
    estilistas: <Estilistas />,
    especialidades: <Especialidades />,
    servicios: <Servicios />,
    cuenta: <Cuenta onCorreo={(correo) => {
      sessionStorage.setItem("barbersleoCorreo", correo);
      setSesion({ ...sesion, correo });
    }} />,
    resumen: <Resumen rol={sesion.rol} />
  };

  const cartel = aviso ? (
    <div className="aviso" role="status">
      <p>{aviso}</p>
      <button type="button" className="aviso-cerrar" onClick={() => setAviso("")} aria-label="Cerrar">×</button>
    </div>
  ) : null;

  if (!sesion.token) {
    const abierta = vistasAbiertas.includes(vista) ? vista : "inicio";
    return (
      <Sitio vista={abierta} onVista={ir}>
        {pantallas[abierta]}
        {cartel}
      </Sitio>
    );
  }

  return (
    <Marco sesion={sesion} vista={vista} onVista={ir} onSalir={salir}>
      {pantallas[vista]}
      {cartel}
    </Marco>
  );
}
