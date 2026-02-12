export default function Footer() {
  return (
    <footer className="bg-white border-t border-gray-100 pt-20 pb-10">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-12 mb-16">
          <div className="col-span-1 md:col-span-1">
            <div className="flex items-center gap-2 mb-6">
              <div className="w-8 h-8 bg-gray-900 rounded-lg flex items-center justify-center">
                <span className="text-white font-bold text-sm">T</span>
              </div>
              <span className="font-black text-lg">TEKSTİL ERP</span>
            </div>
            <p className="text-gray-400 text-sm leading-relaxed">
              Tekstil dünyasında dijital dönüşümün öncüsü. Kaliteyi ve teknolojiyi bir araya getiriyoruz.
            </p>
          </div>

          <div>
            <h4 className="font-bold text-gray-900 mb-6 uppercase text-xs tracking-[0.2em]">Alışveriş</h4>
            <ul className="space-y-4 text-sm text-gray-500 font-medium">
              <li><a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">Tüm Ürünler</a></li>
              <li><a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">Yeni Gelenler</a></li>
              <li><a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">İndirimli Ürünler</a></li>
            </ul>
          </div>

          <div>
            <h4 className="font-bold text-gray-900 mb-6 uppercase text-xs tracking-[0.2em]">Kurumsal</h4>
            <ul className="space-y-4 text-sm text-gray-500 font-medium">
              <li><a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">Hakkımızda</a></li>
              <li><a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">İletişim</a></li>
              <li><a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">KVKK</a></li>
            </ul>
          </div>

          <div>
            <h4 className="font-bold text-gray-900 mb-6 uppercase text-xs tracking-[0.2em]">Bülten</h4>
            <div className="flex gap-2">
              <input 
                type="email" 
                placeholder="E-posta adresiniz" 
                className="bg-gray-50 border-none rounded-xl px-4 py-3 text-sm focus:ring-2 focus:ring-indigo-500 outline-none w-full"
              />
              <button className="bg-gray-900 text-white px-4 rounded-xl hover:bg-indigo-600 transition-all font-bold text-sm">
                Katıl
              </button>
            </div>
          </div>
        </div>

        <div className="border-t border-gray-50 pt-10 flex flex-col md:flex-row justify-between items-center gap-4">
          <p className="text-gray-400 text-[11px] font-bold tracking-widest uppercase">
            © 2026 TEKSTİL ERP. Tüm Hakları Saklıdır.
          </p>
          <div className="flex gap-6 text-[11px] font-bold text-gray-400 uppercase tracking-widest">
            <a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">Instagram</a>
            <a href="#" className="pointer-events-none opacity-50 text-gray-400 font-sans">LinkedIn</a>
          </div>
        </div>
      </div>
    </footer>
  );
}