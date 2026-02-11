"use client";
import { useState, useEffect } from "react";
import { IProduct, IProductFilter } from "@/core/types/product.types";
import { ProductService } from "@/core/services/productService";
import ProductCard from "@/components/ProductCard";
import ProductSkeleton from "@/components/ProductSkeleton";
import FilterSidebar from "@/components/home/FilterSidebar";
import CartToast from "@/components/home/CartToast";

export default function HomePage() {
  const [products, setProducts] = useState<IProduct[]>([]);
  const [cartCount, setCartCount] = useState(0);
  const [toast, setToast] = useState({ show: false, name: "" });
  const [loading, setLoading] = useState(true);
  const [hasMore, setHasMore] = useState(true);

  const [filters, setFilters] = useState<IProductFilter>({
    pageNumber: 1, pageSize: 8, minPrice: undefined, maxPrice: undefined
  });

  useEffect(() => {
    const updateCartInfo = () => {
      const savedCart = JSON.parse(localStorage.getItem("cart") || "[]");
      setCartCount(savedCart.length);
    };

    updateCartInfo();

    const handleCartEvent = (event: any) => {
      updateCartInfo();
      setToast({ show: true, name: event.detail?.name || "Ürün" });
      setTimeout(() => setToast({ show: false, name: "" }), 3000);
    };

    window.addEventListener("ADD_TO_CART", handleCartEvent);
    return () => window.removeEventListener("ADD_TO_CART", handleCartEvent);
  }, []);

  const loadData = async (isNewFilter = false) => {
    setLoading(true);
    try {
      const currentFilters = isNewFilter ? { ...filters, pageNumber: 1 } : filters;
      const data = await ProductService.getAll(currentFilters);
      setProducts(data);
      setHasMore(data.length === (filters.pageSize || 8));
    } catch (err) {
      setHasMore(false);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { loadData(); }, [filters.pageNumber]);

  return (
    <div className="min-h-screen bg-[#FBFBFE] relative">
      <CartToast show={toast.show} productName={toast.name} />

      <div className="max-w-[1400px] mx-auto px-4 py-10 flex flex-col md:flex-row gap-8">
        
        <FilterSidebar 
          filters={filters} 
          setFilters={setFilters} 
          onApply={() => loadData(true)} 
        />

        <section className="flex-1">
          <div className="mb-8 flex justify-between items-end">
            <div>
              <h2 className="text-3xl font-black text-gray-900 tracking-tight">Koleksiyonu Keşfet</h2>
              <p className="text-gray-500 text-sm mt-1">Sizin için seçtiğimiz en yeni tekstil ürünleri.</p>
            </div>

            {/* <button 
              onClick={() => window.location.href = "/cart"} 
              className="relative p-4 bg-white border border-gray-100 rounded-2xl shadow-sm hover:border-indigo-600 transition-all group"
            >
              <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 text-gray-600 group-hover:text-indigo-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z" />
              </svg>
              {cartCount > 0 && (
                <span className="absolute -top-1 -right-1 bg-red-500 text-white text-[10px] w-6 h-6 flex items-center justify-center rounded-full border-2 border-white font-bold">
                  {cartCount}
                </span>
              )}
            </button> */}
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
            {loading 
              ? [...Array(8)].map((_, i) => <ProductSkeleton key={i} />)
              : products.map((p) => <ProductCard key={p.id} product={p} onAddToCart={() => {}} />)
            }
          </div>

          <div className="mt-16 flex justify-center items-center gap-6 font-sans">
            <button 
              disabled={filters.pageNumber === 1 || loading}
              onClick={() => setFilters({...filters, pageNumber: (filters.pageNumber || 1) - 1})}
              className="px-6 py-3 rounded-2xl border bg-white hover:border-indigo-600 transition-all disabled:opacity-20 font-bold text-sm"
            >
              ← Önceki
            </button>
            <button 
              disabled={!hasMore || loading}
              onClick={() => setFilters({...filters, pageNumber: (filters.pageNumber || 1) + 1})}
              className="px-8 py-3 rounded-2xl bg-white border hover:border-indigo-600 transition-all disabled:opacity-20 font-bold text-sm text-indigo-600"
            >
              Sonraki →
            </button>
          </div>
        </section>
      </div>
    </div>
  );
}