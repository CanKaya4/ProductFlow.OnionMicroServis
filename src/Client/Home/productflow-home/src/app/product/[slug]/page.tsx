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

  if (loading) return <div className="flex justify-center py-20 animate-pulse text-indigo-600 font-bold">Yükleniyor...</div>;
  if (!product) return null;
const isValidUrl = product.imageUrl && (product.imageUrl.startsWith('http') || product.imageUrl.startsWith('/'));
  return (
    <div className="max-w-7xl mx-auto px-4 py-10">
      <button onClick={() => router.back()} className="mb-6 text-gray-400 hover:text-indigo-600 font-semibold flex items-center gap-2">
        ← Listeye Dön
      </button>
      
     
      <div className="bg-white rounded-[2.5rem] p-8 md:p-12 shadow-sm border border-gray-50 flex flex-col md:flex-row gap-12">
       <div className="w-full md:w-1/2 relative aspect-square md:aspect-[4/5] bg-gray-50 rounded-[2rem] overflow-hidden">
    <Image
      src={isValidUrl ? product.imageUrl : "/placeholder.png"}
      alt={product.name}
      fill 
      className="object-cover group-hover:scale-105 transition-transform duration-500"
      sizes="(max-width: 768px) 100vw, 50vw"
      priority  
    />
  </div>
        
        <div className="flex-1 space-y-6">
          <h1 className="text-4xl font-black text-gray-900 leading-tight">{product.name}</h1>
          <div className="text-3xl font-bold text-indigo-600">{product.price.toLocaleString()} TL</div>
          <p className="text-gray-500 leading-relaxed text-lg">
            {product.description || "Bu ürün tekstil ERP sistemimizde kayıtlı özel koleksiyon parçasıdır."}
          </p>
          
          <button className="w-full md:w-auto px-12 py-4 bg-gray-900 text-white rounded-2xl font-bold hover:bg-indigo-600 transition-all shadow-xl shadow-gray-200">
            Sepete Ekle
          </button>
        </div>
      </div>
    </div>
  );
}