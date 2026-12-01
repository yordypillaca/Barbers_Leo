export const TAMANO = 10;

export function paginasDe(total) {
  return Math.max(1, Math.ceil(total / TAMANO));
}

export function cortar(lista, pagina) {
  const total = paginasDe(lista.length);
  const actual = Math.min(pagina, total);
  const inicio = (actual - 1) * TAMANO;
  return { items: lista.slice(inicio, inicio + TAMANO), actual, total };
}

export default function Paginacion({ pagina, total, onCambio }) {
  if (total <= 1)
    return null;
  return (
    <div className="paginacion">
      <button type="button" className="secundario" disabled={pagina <= 1} onClick={() => onCambio(pagina - 1)}>Anterior</button>
      <span>{pagina} de {total}</span>
      <button type="button" className="secundario" disabled={pagina >= total} onClick={() => onCambio(pagina + 1)}>Siguiente</button>
    </div>
  );
}
