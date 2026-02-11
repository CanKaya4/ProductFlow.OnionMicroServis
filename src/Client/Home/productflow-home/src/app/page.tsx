"use client";
import { useState, useEffect } from "react";
import { IProduct, IProductFilter } from "@/core/types/product.types";
import { ProductService } from "@/core/services/productService";
import ProductCard from "@/components/ProductCard";
import ProductSkeleton from "@/components/ProductSkeleton";

export default function HomePage() {
  const [products, setProducts] = useState<IProduct[]>([]);
  const [loading, setLoading] = useState(true);
  const [hasMore, setHasMore] = useState(true); 
  
  const [filters, setFilters] = useState<IProductFilter>({
    pageNumber: 1,
    pageSize: 5,
    minPrice: undefined,
    maxPrice: undefined
  });

  const loadData = async (isNewFilter = false) => {
    setLoading(true);
    try {
      const currentFilters = isNewFilter ? { ...filters, pageNumber: 1 } : filters;
      if (isNewFilter) setFilters(currentFilters);

      const data = await ProductService.getAll(currentFilters);
      setProducts(data);

      setHasMore(data.length === filters.pageSize);
    } catch (err) {
      console.error("Yükleme hatası:", err);
      setHasMore(false);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [filters.pageNumber]);

  return (
    <div className="min-h-screen bg-[#FBFBFE]">

      <div className="max-w-[1400px] mx-auto px-4 py-10 flex flex-col md:flex-row gap-8">
        
        <aside className="w-full md:w-72 flex-shrink-0">
          <div className="sticky top-24 space-y-8 bg-white p-7 rounded-[2rem] border border-gray-100 shadow-sm">
            <div>
              <h3 className="text-xl font-extrabold text-gray-900 mb-6 flex items-center gap-2">
                <span className="w-1.5 h-6 bg-indigo-600 rounded-full"></span>
                Filtrele
              </h3>
              
              <div className="space-y-6">
                <div className="space-y-3">
                  <label className="text-sm font-bold text-gray-700 tracking-wide uppercase">Fiyat Aralığı</label>
                  <div className="grid grid-cols-2 gap-3">
                    <input 
                      type="number" 
                      placeholder="Min"
                      className="w-full bg-gray-50 border border-transparent rounded-xl px-3 py-2.5 focus:bg-white focus:ring-2 focus:ring-indigo-500/20 outline-none transition-all text-sm"
                      onChange={(e) => setFilters({...filters, minPrice: e.target.value ? Number(e.target.value) : undefined})}
                    />
                    <input 
                      type="number" 
                      placeholder="Max"
                      className="w-full bg-gray-50 border border-transparent rounded-xl px-3 py-2.5 focus:bg-white focus:ring-2 focus:ring-indigo-500/20 outline-none transition-all text-sm"
                      onChange={(e) => setFilters({...filters, maxPrice: e.target.value ? Number(e.target.value) : undefined})}
                    />
                  </div>
                </div>

                <button 
                  onClick={() => loadData(true)}
                  className="w-full bg-gray-900 text-white py-3.5 rounded-2xl font-bold hover:bg-indigo-600 transition-all shadow-lg shadow-gray-200 active:scale-95"
                >
                  Sonuçları Uygula
                </button>

                <button 
                  onClick={() => {
                    setFilters({ pageNumber: 1, pageSize: 5 });
                  }}
                  className="w-full text-gray-400 text-xs font-semibold hover:text-red-500 transition-colors"
                >
                  Filtreleri Sıfırla
                </button>
              </div>
            </div>
          </div>
        </aside>

        <section className="flex-1">
          <div className="mb-8 flex justify-between items-end">
            <div>
              <h2 className="text-3xl font-black text-gray-900 tracking-tight">Koleksiyonu Keşfet</h2>
              <p className="text-gray-500 text-sm mt-1">Sizin için seçtiğimiz en yeni tekstil ürünleri.</p>
            </div>
            <span className="text-xs font-bold text-indigo-600 bg-indigo-50 px-3 py-1 rounded-full uppercase">
              Sayfa {filters.pageNumber}
            </span>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
            {loading 
              ? [...Array(5)].map((_, i) => <ProductSkeleton key={i} />)
              : products.map((p) => <ProductCard key={p.id} product={p} onAddToCart={() => {}} />)
            }
          </div>

          <div className="mt-16 flex justify-center items-center gap-6">
             <button 
              disabled={filters.pageNumber === 1 || loading}
              onClick={() => setFilters({...filters, pageNumber: (filters.pageNumber || 1) - 1})}
              className="group flex items-center gap-2 px-6 py-3 rounded-2xl border border-gray-100 bg-white hover:border-indigo-600 transition-all disabled:opacity-20 font-bold text-sm text-gray-700"
            >
              <span>←</span> Önceki
            </button>
            
            <button 
              disabled={!hasMore || loading}
              onClick={() => setFilters({...filters, pageNumber: (filters.pageNumber || 1) + 1})}
              className="group flex items-center gap-2 px-8 py-3 rounded-2xl bg-white border border-gray-100 hover:border-indigo-600 transition-all disabled:opacity-20 font-bold text-sm text-indigo-600 shadow-sm"
            >
              Sonraki <span>→</span>
            </button>
          </div>
        </section>

      </div>
    </div>
  );
}