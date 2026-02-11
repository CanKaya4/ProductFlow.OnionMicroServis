"use client";
import { useState } from "react";
import { useRouter } from "next/navigation";
import { apiFetch } from "@/core/api/apiClient";
import Link from "next/link";
import { IRegisterRequest } from "@/core/types/auth.types";
import { AuthService } from "@/core/services/authService";

export default function RegisterPage() {
  const [formData, setFormData] = useState<IRegisterRequest>({
    fullName: "",
    email: "",
    userName: "",
    password: ""
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const router = useRouter();

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError("");

    try {
      const response = await apiFetch("/Auth/register", {
        method: "POST",
        body: JSON.stringify(formData),
      });

      const result = await response.json();

      if (result.isSuccess) {
        router.push("/login?registered=true");
      } else {
        setError(result.message || "Kayıt işlemi başarısız.");
      }
    } catch (err) {
      setError("Sunucuya bağlanılamadı.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-[#F8F9FA] px-4 py-12">
      <div className="max-w-lg w-full space-y-8 bg-white p-8 md:p-12 rounded-[2.5rem] shadow-xl shadow-gray-200/50 border border-gray-50">
        <div className="text-center">
          <div className="mx-auto h-14 w-14 bg-indigo-600 rounded-2xl flex items-center justify-center shadow-lg shadow-indigo-200 mb-6">
            <span className="text-white font-bold text-3xl">T</span>
          </div>
          <h2 className="text-3xl font-extrabold text-gray-900 tracking-tight">Hesap Oluştur</h2>
          <p className="mt-2 text-sm text-gray-500">
            Aramıza katıl ve tekstil dünyasını keşfet.
          </p>
        </div>

        <form className="mt-8 space-y-5" onSubmit={handleRegister}>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          
            <div className="space-y-1">
              <label className="text-xs font-bold text-gray-700 uppercase ml-1">Ad Soyad</label>
              <input
                name="fullName"
                type="text"
                required
                className="w-full px-4 py-3 rounded-xl border border-gray-100 bg-gray-50/50 focus:bg-white focus:outline-none focus:ring-2 focus:ring-indigo-500 transition-all"
                placeholder="Ali Yılmaz"
                onChange={handleChange}
              />
            </div>
          
            <div className="space-y-1">
              <label className="text-xs font-bold text-gray-700 uppercase ml-1">Kullanıcı Adı</label>
              <input
                name="userName"
                type="text"
                required
                className="w-full px-4 py-3 rounded-xl border border-gray-100 bg-gray-50/50 focus:bg-white focus:outline-none focus:ring-2 focus:ring-indigo-500 transition-all"
                placeholder="aliylmz"
                onChange={handleChange}
              />
            </div>
          </div>

    
          <div className="space-y-1">
            <label className="text-xs font-bold text-gray-700 uppercase ml-1">E-posta Adresi</label>
            <input
              name="email"
              type="email"
              required
              className="w-full px-4 py-3 rounded-xl border border-gray-100 bg-gray-50/50 focus:bg-white focus:outline-none focus:ring-2 focus:ring-indigo-500 transition-all"
              placeholder="ali@example.com"
              onChange={handleChange}
            />
          </div>

         
          <div className="space-y-1">
            <label className="text-xs font-bold text-gray-700 uppercase ml-1">Şifre</label>
            <input
              name="password"
              type="password"
              required
              className="w-full px-4 py-3 rounded-xl border border-gray-100 bg-gray-50/50 focus:bg-white focus:outline-none focus:ring-2 focus:ring-indigo-500 transition-all"
              placeholder="••••••••"
              onChange={handleChange}
            />
          </div>

          {error && (
            <div className="bg-red-50 text-red-600 text-xs p-3 rounded-lg border border-red-100">
              {error}
            </div>
          )}

          <button
            type="submit"
            disabled={loading}
            className="w-full py-4 bg-indigo-600 hover:bg-indigo-700 text-white font-bold rounded-2xl shadow-lg shadow-indigo-100 transition-all transform active:scale-[0.98]"
          >
            {loading ? "Kaydediliyor..." : "Üye Ol"}
          </button>
        </form>

        <p className="text-center text-sm text-gray-500 mt-6">
          Zaten hesabın var mı?{" "}
          <Link href="/login" className="text-indigo-600 font-bold hover:underline">
            Giriş Yap
          </Link>
        </p>
      </div>
    </div>
  );
}