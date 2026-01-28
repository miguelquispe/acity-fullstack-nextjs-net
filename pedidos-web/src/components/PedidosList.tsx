"use client";
import { useEffect, useState } from "react";
import { getPedidos } from "@/services/pedidos-api";
import { Pedido } from "@/core/types/Pedidos";

export default function PedidosList() {
  const [pedidos, setPedidos] = useState<Pedido[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    getPedidos()
      .then(setPedidos)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="p-4">Cargando pedidos...</div>;
  if (error) return <div className="p-4 text-red-600">{error}</div>;

  return (
    <div className="overflow-x-auto">
      <table className="min-w-full bg-white rounded shadow">
        <thead>
          <tr>
            <th className="px-4 py-2 border-b">ID</th>
            <th className="px-4 py-2 border-b">Número</th>
            <th className="px-4 py-2 border-b">Cliente</th>
            <th className="px-4 py-2 border-b">Estado</th>
          </tr>
        </thead>
        <tbody>
          {pedidos.map((pedido: Pedido) => (
            <tr key={pedido.id} className="hover:bg-gray-100">
              <td className="px-4 py-2 border-b">{pedido.id}</td>
              <td className="px-4 py-2 border-b">{pedido.numeroPedido}</td>
              <td className="px-4 py-2 border-b">{pedido.cliente}</td>
              <td className="px-4 py-2 border-b">{pedido.estado}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
