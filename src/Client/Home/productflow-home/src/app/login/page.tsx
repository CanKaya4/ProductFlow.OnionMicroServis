"use client";
import { useState } from "react";
import { useRouter } from "next/navigation";
import { apiFetch } from "@/core/api/apiClient";
import Link from "next/link";

export default function LoginPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const router = useRouter();
  const handleLogin = async (e: React.FormEvent) => {
  e.preventDefault();
  setLoading(true);
  setError("");
  try {
    const response = await apiFetch("/Auth/login", {
      method: "POST",
      body: JSON.stringify({ email, password }),
    });
    const result = await response.json();
    if (result.isSuccess) {
      const { accessToken, refreshToken } = result.data;
      document.cookie = `token=${result.data.accessToken}; path=/; max-age=3600; SameSite=Lax`;
      localStorage.setItem("token", accessToken);
      localStorage.setItem("refreshToken", refreshToken);

      router.push("/"); 
    } else {
      setError(result.message || "Giriş bilgileri hatalı!");
    }
  } catch (err: any) {
    setError("Sunucuya bağlanılamadı.");
  } finally {
    setLoading(false);
  }
};
  return (
    <div className="min-h-screen flex items-center justify-center bg-[#F8F9FA] px-4">
      <div className="max-w-md w-full space-y-8 bg-white p-10 rounded-3xl shadow-xl shadow-gray-200/50 border border-gray-100">
        <div className="text-center">
          <div className="mx-auto h-12 w-12 bg-indigo-600 rounded-xl flex items-center justify-center shadow-lg shadow-indigo-200 mb-4">
            <span className="text-white font-bold text-2xl">T</span>
          </div>
          <h2 className="text-3xl font-extrabold text-gray-900 italic">Hoş Geldiniz</h2>
          <p className="mt-2 text-sm text-gray-500">TekstilERP sistemine giriş yapın</p>
        </div>

        <form className="mt-8 space-y-6" onSubmit={handleLogin}>
          <div className="space-y-4">
            <div>
              <label className="text-sm font-semibold text-gray-700 ml-1">E-posta</label>
              <input
                type="email"
                required
                className="appearance-none rounded-xl relative block w-full px-4 py-3 border border-gray-200 placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent transition-all"
                placeholder="ali@tekstilerp.com"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
              />
            </div>
            <div>
              <label className="text-sm font-semibold text-gray-700 ml-1">Şifre</label>
              <input
                type="password"
                required
                className="appearance-none rounded-xl relative block w-full px-4 py-3 border border-gray-200 placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent transition-all"
                placeholder="••••••••"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
              />
            </div>
          </div>
          {error && (
            <div className="text-red-500 text-sm bg-red-50 p-3 rounded-lg border border-red-100 animate-shake">
              {error}
            </div>
          )}
          <div>
            <button
              type="submit"
              disabled={loading}
              className={`group relative w-full flex justify-center py-3 px-4 border border-transparent text-sm font-bold rounded-xl text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 transition-all ${
                loading ? "opacity-70 cursor-not-allowed" : ""
              }`}
            >
              {loading ? "Giriş Yapılıyor..." : "Giriş Yap"}
            </button>
          </div>
        </form>
        <div className="mt-8 text-center">
          <p className="text-sm text-gray-500">
            Hesabınız yok mu?{" "}
           <Link href="/register" className="font-bold text-indigo-600 hover:underline">
            Hemen Kayıt Ol
          </Link>
          </p>
        </div>
      </div>
    </div>
  );
}