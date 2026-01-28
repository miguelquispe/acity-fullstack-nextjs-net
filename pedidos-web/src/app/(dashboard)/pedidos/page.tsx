import PedidosList from "@/components/PedidosList";
import RequireAuth from "@/components/RequireAuth";

export default function PedidosPage() {
  return (
    <RequireAuth>
      <main className="flex flex-col min-h-screen bg-gray-50">
        <header className="bg-white shadow p-4 flex items-center justify-between">
          <h1 className="text-xl font-bold">Pedidos</h1>
          {/* Aquí puedes agregar un botón de logout o navegación */}
        </header>
        <section className="flex-1 p-4">
          <PedidosList />
        </section>
      </main>
    </RequireAuth>
  );
}
