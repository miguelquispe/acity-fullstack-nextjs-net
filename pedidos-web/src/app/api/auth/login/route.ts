// API route para proxy de autenticación con el backend GestionPedidos
import { NextRequest, NextResponse } from 'next/server';

export async function POST(req: NextRequest) {
    process.env.NODE_TLS_REJECT_UNAUTHORIZED = '0';
  const body = await req.json();
  // Cambia la URL por la de tu backend real
  const backendUrl = process.env.BACKEND_URL || 'http://localhost:5000/api';
  console.log(backendUrl)

  const response = await fetch(`${backendUrl}/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });

  const data = await response.json();
  // Puedes manejar el JWT aquí, por ejemplo, guardarlo en una cookie
  return NextResponse.json(data, { status: response.status });
}
