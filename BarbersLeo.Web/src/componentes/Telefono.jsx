export const paises = [
  { codigo: "51", nombre: "Perú", digitos: 9 },
  { codigo: "57", nombre: "Colombia", digitos: 10 },
  { codigo: "593", nombre: "Ecuador", digitos: 9 },
  { codigo: "56", nombre: "Chile", digitos: 9 },
  { codigo: "54", nombre: "Argentina", digitos: 10 },
  { codigo: "591", nombre: "Bolivia", digitos: 8 },
  { codigo: "52", nombre: "México", digitos: 10 },
  { codigo: "34", nombre: "España", digitos: 9 },
  { codigo: "1", nombre: "Estados Unidos", digitos: 10 }
];

export function paisDe(codigo) {
  return paises.find((pais) => pais.codigo === codigo) || paises[0];
}

export function partirTelefono(valor) {
  const texto = String(valor || "").trim();
  const conCodigo = texto.match(/^\+(\d+)\s*(\d*)$/);
  if (conCodigo) {
    const pais = paisDe(conCodigo[1]);
    return { codigo: pais.codigo, numero: conCodigo[2].slice(0, pais.digitos) };
  }
  const peru = paises[0];
  return { codigo: peru.codigo, numero: texto.replace(/\D/g, "").slice(0, peru.digitos) };
}

export function armarTelefono(codigo, numero) {
  return `+${codigo} ${numero}`;
}

export default function Telefono({ codigo, numero, onCambio }) {
  const pais = paisDe(codigo);

  function elegir(nuevo) {
    const elegido = paisDe(nuevo);
    onCambio(elegido.codigo, numero.replace(/\D/g, "").slice(0, elegido.digitos));
  }

  function escribir(texto) {
    onCambio(codigo, texto.replace(/\D/g, "").slice(0, pais.digitos));
  }

  return (
    <div className="telefono">
      <label>País
        <select value={pais.codigo} onChange={(e) => elegir(e.target.value)}>
          {paises.map((item) => (
            <option key={item.codigo} value={item.codigo}>{item.nombre} +{item.codigo}</option>
          ))}
        </select>
      </label>
      <label>Teléfono
        <input
          inputMode="numeric"
          autoComplete="tel-national"
          value={numero}
          onChange={(e) => escribir(e.target.value)}
          required
          minLength={pais.digitos}
          maxLength={pais.digitos}
          pattern={`\\d{${pais.digitos}}`}
          title={`${pais.digitos} números`}
        />
      </label>
    </div>
  );
}
