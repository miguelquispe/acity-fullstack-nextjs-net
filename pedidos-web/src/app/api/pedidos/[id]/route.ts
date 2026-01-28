// API route para manejar pedidos individuales (GET, PUT, DELETE)
import { NextRequest, NextResponse } from 'next/server';

const BASE_URL = process.env.BACKEND_URL + '/api/pedidos' || 'http://localhost:5000/api/pedidos';

export async function GET(req: NextRequest, { params }: { params: { id: string } }) {
  const token = req.headers.get('x-access-token') || '';
  const res = await fetch(`${BASE_URL}/${params.id}`, {
    method: 'GET',
    headers: {
      'Authorization': token ? `Bearer ${token}` : '',
      'Content-Type': 'application/json',
    },
  });
  const data = await res.json();
  return NextResponse.json(data, { status: res.status });
}

export async function PUT(req: NextRequest, { params }: { params: { id: string } }) {
  const body = await req.json();
  const token = req.headers.get('x-access-token') || '';
  const res = await fetch(`${BASE_URL}/${params.id}`, {
    method: 'PUT',
    headers: {
      'Authorization': token ? `Bearer ${token}` : '',
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(body),
  });
  const data = await res.json();
  return NextResponse.json(data, { status: res.status });
}

export async function DELETE(req: NextRequest, { params }: { params: { id: string } }) {
  const token = req.headers.get('x-access-token') || '';
  const res = await fetch(`${BASE_URL}/${params.id}`, {
    method: 'DELETE',
    headers: {
      'Authorization': token ? `Bearer ${token}` : '',
      'Content-Type': 'application/json',
    },
  });
  const data = await res.json();
  return NextResponse.json(data, { status: res.status });
}
