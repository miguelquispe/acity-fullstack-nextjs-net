import { Pedido } from '@/core/types/Pedidos';
import { fetchWithAuth } from './fetchWithAuth';

export async function getPedidos(): Promise<Pedido[]> {
  console.log("Fetching pedidos...");
  const res = await fetchWithAuth('/api/pedidos', {
    method: 'GET',
    cache: 'no-store',
  });
  if (!res.ok) throw new Error('Error al obtener pedidos');
  const data = await res.json();
  return data.data || [];
}

export async function getPedidoById(id: number | string): Promise<Pedido | null> {
  if (typeof window === 'undefined') return null;
  const res = await fetchWithAuth(`/api/pedidos/${id}`, {
    method: 'GET',
    cache: 'no-store',
  });
  if (!res.ok) return null;
  const data = await res.json();
  return data.data || null;
}

export async function createPedido(pedido: Partial<Pedido>): Promise<Pedido | null> {
  if (typeof window === 'undefined') return null;
  const res = await fetchWithAuth('/api/pedidos', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(pedido),
  });
  if (!res.ok) return null;
  const data = await res.json();
  return data.data || null;
}

export async function updatePedido(id: number | string, pedido: Partial<Pedido>): Promise<boolean> {
  if (typeof window === 'undefined') return false;
  const res = await fetchWithAuth(`/api/pedidos/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(pedido),
  });
  return res.ok;
}

export async function deletePedido(id: number | string): Promise<boolean> {
  if (typeof window === 'undefined') return false;
  const res = await fetchWithAuth(`/api/pedidos/${id}`, {
    method: 'DELETE',
  });
  return res.ok;
}
