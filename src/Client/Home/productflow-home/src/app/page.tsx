"use client";
import { useEffect, useState } from "react";
import { IProduct } from "@/core/types/product.types";
import { ProductService } from "@/core/services/productService";
import ProductCard from "@/components/ProductCard";

export default function HomePage() {
  const [products, setProducts] = useState<IProduct[]>([]);
  const [loading, setLoading] = useState(true);

 useEffect(() => {
  
    const loadData = async () => {
      setLoading(true);
    
      const timer = new Promise((resolve) => setTimeout(resolve, 2000));
      
      try {
        const [data] = await Promise.all([ProductService.getAll(), timer]);
        setProducts(data);
      } catch (err) {
        console.error("Hata:", err);
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, []);

  const addToCart = (product: IProduct) => {
    const cart = JSON.parse(localStorage.getItem("cart") || "[]");
    localStorage.setItem("cart", JSON.stringify([...cart, product]));

    window.dispatchEvent(new Event("cartUpdated"));
    alert(`${product.name} sepete eklendi!`);
  };

  return (
    <div className="min-h-screen bg-[#F8F9FA]">
    
      <nav className="sticky top-0 z-50 bg-white/80 backdrop-blur-md border-b border-gray-100">
        <div className="max-w-7xl mx-auto px-4 h-16 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <div className="w-8 h-8 bg-indigo-600 rounded-lg flex items-center justify-center shadow-lg shadow-indigo-200">
              <span className="text-white font-bold text-lg">T</span>
            </div>
            <span className="font-bold text-xl tracking-tight text-gray-800 italic">TekstilERP</span>
          </div>

          <button 
            onClick={() => window.location.href = 'http://localhost:3001'}
            className="relative p-2 text-gray-600 hover:text-indigo-600 transition-colors"
          >
            <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z" />
            </svg>
            <span className="absolute top-0 right-0 bg-red-500 text-white text-[10px] w-4 h-4 rounded-full flex items-center justify-center font-bold">
              !
            </span>
          </button>
        </div>
      </nav>

      
      <main className="max-w-7xl mx-auto px-4 py-12">
        <div className="mb-10 text-center md:text-left">
          <h1 className="text-4xl font-extrabold text-gray-900 tracking-tight mb-2">
            En Yeni Ürünlerimiz
          </h1>
          <p className="text-gray-500 max-w-2xl">
           
          </p>
        </div>

        {loading ? (
          <div className="grid grid-cols-2 md:grid-cols-4 gap-6 animate-pulse">
            {[...Array(8)].map((_, i) => (
              <div key={i} className="h-64 bg-gray-200 rounded-2xl"></div>
            ))}
          </div>
        ) : (
          <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 gap-6">
            {products.map((p) => (
              <ProductCard key={p.id} product={p} onAddToCart={addToCart} />
            ))}
          </div>
        )}
      </main>
    </div>
  );
}