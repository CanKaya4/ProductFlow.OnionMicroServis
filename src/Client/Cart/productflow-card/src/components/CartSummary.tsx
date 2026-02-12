"use client";

interface Props {
  totalPrice: number;
}

export default function CartSummary({ totalPrice }: Props) {
  return (
    <div className="lg:sticky lg:top-8 h-fit">
      <div className="bg-white p-8 rounded-[2.5rem] shadow-2xl shadow-gray-200 border border-gray-50">
        <h2 className="text-2xl font-bold mb-8 text-gray-800">Sipariş Özeti</h2>
        <div className="space-y-5">
          <div className="flex justify-between text-gray-500 font-medium">
            <span>Ara Toplam</span>
            <span className="text-gray-900 font-bold">{totalPrice.toLocaleString('tr-TR')} TL</span>
          </div>
          <div className="flex justify-between text-gray-500 font-medium">
            <span>Kargo</span>
            <span className="text-green-600 font-bold text-sm bg-green-50 px-3 py-1 rounded-full uppercase italic">Bedava</span>
          </div>
          <hr className="border-gray-100" />
          <div className="flex justify-between items-end">
            <span className="text-gray-400 font-bold uppercase text-[10px] tracking-widest">Toplam</span>
            <span className="text-4xl font-black text-indigo-600 tracking-tighter">
              {totalPrice.toLocaleString('tr-TR')} <span className="text-lg">TL</span>
            </span>
          </div>
        </div>
        <div className="mt-10">
          <button className="w-full bg-indigo-600 text-white py-5 rounded-[1.5rem] font-bold text-lg hover:bg-indigo-700 transition shadow-xl shadow-indigo-100 active:scale-95">
            Ödemeye Geç
          </button>
        </div>
      </div>
    </div>
  );
}