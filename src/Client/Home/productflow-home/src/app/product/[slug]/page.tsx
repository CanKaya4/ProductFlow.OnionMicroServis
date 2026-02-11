"use client";
import { useEffect, useState } from "react";
import { useParams, useRouter } from "next/navigation";
import { ProductService } from "@/core/services/productService";
import { IProduct } from "@/core/types/product.types";
import Image from "next/image";

export default function ProductDetailPage() {
  const { slug } = useParams();
  const router = useRouter();
  const [product, setProduct] = useState<IProduct | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (slug) {
      ProductService.getBySlug(slug as string)
        .then((data) => {
          if (data) setProduct(data);
          else router.push("/404");
        })
        .finally(() => setLoading(false));
    }
  }, [slug, router]);

  const handleButtonClick = (e: React.MouseEvent) => {
    e.preventDefault();
    if (!product) return;

    try {
      if (typeof window !== 'undefined') {
        // 1. LocalStorage'dan mevcut sepeti al
        const rawCart = localStorage.getItem("cart");
        const existingCart = rawCart ? JSON.parse(rawCart) : [];

        // 2. Ürünü hazırla
        const isValidUrl = product.imageUrl && product.imageUrl !== "string" && (product.imageUrl.startsWith('http') || product.imageUrl.startsWith('/'));
        const displayImage = isValidUrl ? product.imageUrl : "https://images.pexels.com/photos/28216688/pexels-photo-28216688.png";

        const productForCart = {
          ...product,
          image: displayImage
        };

        // 3. Sepete ekle ve kaydet
        const updatedCart = [...existingCart, productForCart];
        localStorage.setItem("cart", JSON.stringify(updatedCart));

        // 4. CustomEvent fırlat (Navbar vb. bileşenlerin sayıyı güncellemesi için)
        window.dispatchEvent(new CustomEvent("ADD_TO_CART", { detail: product }));

        // 5. Opsiyonel: Kullanıcıyı sepet sayfasına yönlendirmek istersen:
        // window.location.href = `http://localhost:3001/cart?productId=${product.id}`;
        
        alert("Ürün sepete eklendi!");
      }
    } catch (error) {
      console.error("LocalStorage hatası:", error);
    }
  };

  if (loading) return <div className="flex justify-center py-20 animate-pulse text-indigo-600 font-bold">Yükleniyor...</div>;
  if (!product) return null;

  const isValidUrl = product.imageUrl && product.imageUrl !== "string" && (product.imageUrl.startsWith('http') || product.imageUrl.startsWith('/'));

  return (
    <div className="max-w-7xl mx-auto px-4 py-10">
      <button onClick={() => router.back()} className="mb-6 text-gray-400 hover:text-indigo-600 font-semibold flex items-center gap-2">
        ← Listeye Dön
      </button>

      <div className="bg-white rounded-[2.5rem] p-8 md:p-12 shadow-sm border border-gray-50 flex flex-col md:flex-row gap-12">
        <div className="w-full md:w-1/2 relative aspect-square md:aspect-[4/5] bg-gray-50 rounded-[2rem] overflow-hidden">
          <Image
            src={isValidUrl ? product.imageUrl : "https://images.pexels.com/photos/28216688/pexels-photo-28216688.png"}
            alt={product.name}
            fill
            className="object-cover"
            sizes="(max-width: 768px) 100vw, 50vw"
            priority
          />
        </div>

        <div className="flex-1 space-y-6 flex flex-col justify-center">
          <h1 className="text-4xl font-black text-gray-900 leading-tight">{product.name}</h1>
          <div className="flex items-center gap-4">
            <div className="text-3xl font-bold text-indigo-600">{product.price.toLocaleString()} TL</div>
            <span className="text-xs font-semibold text-green-600 bg-green-50 px-2 py-1 rounded-md text-nowrap">Ücretsiz Kargo</span>
          </div>
          
          <p className="text-gray-500 leading-relaxed text-lg">
            {product.description || "Bu ürün tekstil ERP sistemimizde kayıtlı özel koleksiyon parçasıdır."}
          </p>

          <div className="pt-4">
            <button
              onClick={handleButtonClick}
              className="group flex items-center justify-center gap-3 bg-gray-900 text-white px-10 py-4 rounded-xl hover:bg-indigo-600 transition-all duration-300 shadow-lg active:scale-95"
            >
              <span className="font-bold">Sepete Ekle</span>
              <div className="bg-white/10 p-1 rounded-md">
                <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
                </svg>
              </div>
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}