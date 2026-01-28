// API route para manejar pedidos (GET y POST)
import { NextRequest, NextResponse } from 'next/server';

const BACKEND_URL = process.env.BACKEND_URL || 'http://localhost:5000/';


export async function GET(req: NextRequest) {
  // Leer el token enviado desde el cliente (header personalizado)
  const token = req.headers.get('x-access-token') || '';
  const res = await fetch(`${BACKEND_URL}/api/pedidos`, {
    method: 'GET',
    headers: {
      'Authorization': token ? `Bearer ${token}` : '',
      'Content-Type': 'application/json',
    },
  });
  const data = await res.json();
  return NextResponse.json(data, { status: res.status });
}

export async function POST(req: NextRequest) {
  const body = await req.json();
  const token = req.headers.get('x-access-token') || '';
  const res = await fetch(`${BACKEND_URL}/api/pedidos`, {
    method: 'POST',
    headers: {
      'Authorization': token ? `Bearer ${token}` : '',
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(body),
  });
  const data = await res.json();
  return NextResponse.json(data, { status: res.status });
}
