"use client";
import { IProductFilter } from "@/core/types/product.types";

interface Props {
  filters: IProductFilter;
  setFilters: (filters: IProductFilter) => void;
  onApply: () => void;
}

export default function FilterSidebar({ filters, setFilters, onApply }: Props) {
  return (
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
                  value={filters.minPrice || ""}
                  className="w-full bg-gray-50 border border-transparent rounded-xl px-3 py-2.5 focus:bg-white focus:ring-2 focus:ring-indigo-500/20 outline-none transition-all text-sm"
                  onChange={(e) => setFilters({...filters, minPrice: e.target.value ? Number(e.target.value) : undefined})}
                />
                <input 
                  type="number" 
                  placeholder="Max"
                  value={filters.maxPrice || ""}
                  className="w-full bg-gray-50 border border-transparent rounded-xl px-3 py-2.5 focus:bg-white focus:ring-2 focus:ring-indigo-500/20 outline-none transition-all text-sm"
                  onChange={(e) => setFilters({...filters, maxPrice: e.target.value ? Number(e.target.value) : undefined})}
                />
              </div>
            </div>

            <button 
              onClick={onApply}
              className="w-full bg-gray-900 text-white py-3.5 rounded-2xl font-bold hover:bg-indigo-600 transition-all shadow-lg shadow-gray-200 active:scale-95"
            >
              Sonuçları Uygula
            </button>

            <button 
              onClick={() => setFilters({ pageNumber: 1, pageSize: 8 })}
              className="w-full text-gray-400 text-xs font-semibold hover:text-red-500 transition-colors"
            >
              Filtreleri Sıfırla
            </button>
          </div>
        </div>
      </div>
    </aside>
  );
}