"use client";
import { useState } from "react";
import { useRouter } from "next/navigation";

interface LoginFormState {
  email: string;
  password: string;
  error?: string;
}

export default function LoginForm() {
  const router = useRouter();
  const [form, setForm] = useState<LoginFormState>({
    email: "",
    password: "",
  });
  const [loading, setLoading] = useState(false);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setForm((f) => ({ ...f, error: undefined }));
    try {
      const res = await fetch("/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          email: form.email,
          password: form.password,
        }),
      });

      console.log("res.ok:", res.ok, "status:", res.status);
      const data = await res.json();
      console.log("data:", data);
      if (!res.ok) {
        setForm((f) => ({
          ...f,
          error:
            data.message || `Error de autenticación (status: ${res.status})`,
        }));
      } else {
        // Guarda el token en localStorage
        if (data.data && data.data.token) {
          console.log("token:", data.data.token);
          localStorage.setItem("token", data.data.token);
        }
        router.push("/pedidos");
      }
    } catch (err) {
      console.error("Error en login:", err);
      setForm((f) => ({ ...f, error: "Error de red" }));
    } finally {
      setLoading(false);
    }
  };

  return (
    <form className="space-y-4" onSubmit={handleSubmit}>
      <div>
        <label className="block text-sm font-medium mb-1">Usuario</label>
        <input
          name="email"
          type="text"
          className="w-full border rounded px-3 py-2"
          value={form.email}
          onChange={handleChange}
          required
        />
      </div>
      <div>
        <label className="block text-sm font-medium mb-1">Contraseña</label>
        <input
          name="password"
          type="password"
          className="w-full border rounded px-3 py-2"
          value={form.password}
          onChange={handleChange}
          required
        />
      </div>
      {form.error && <div className="text-red-600 text-sm">{form.error}</div>}
      <button
        type="submit"
        className="w-full bg-blue-600 text-white py-2 rounded hover:bg-blue-700 disabled:opacity-50"
        disabled={loading}
      >
        {loading ? "Ingresando..." : "Ingresar"}
      </button>
    </form>
  );
}
