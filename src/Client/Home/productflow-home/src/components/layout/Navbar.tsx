// components/layout/Navbar.tsx
import Link from "next/link";
import CartButton from "./CartButton"; 

export default function Navbar() {
  return (
    <nav className="sticky top-0 z-50 bg-white/80 backdrop-blur-md border-b border-gray-100 font-sans">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-20">
          
          <Link href="/" className="flex items-center gap-2 group">
            <div className="w-10 h-10 bg-indigo-600 rounded-xl flex items-center justify-center shadow-lg shadow-indigo-200 group-hover:rotate-6 transition-transform">
              <span className="text-white font-black text-xl italic">T</span>
            </div>
            <div className="flex flex-col leading-none">
              <span className="text-lg font-black text-gray-900 tracking-tight">TEKSTİL</span>
              <span className="text-[10px] font-bold text-indigo-600 tracking-[0.3em] uppercase">ERP Portal</span>
            </div>
          </Link>
          <div className="hidden md:flex items-center gap-10 text-[11px] font-bold text-gray-400 uppercase tracking-[0.2em]">
            <Link href="/" className="pointer-events-none opacity-50 text-gray-400 font-sans">Koleksiyon</Link>
            <Link href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">Kategoriler</Link>
            <Link href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">İletişim</Link>
          </div>

          <div className="flex items-center gap-3">
            <CartButton />
          </div>
        </div>
      </div>
    </nav>
  );
}