"use client";

interface Props {
  show: boolean;
  productName: string;
}

export default function CartToast({ show, productName }: Props) {
  if (!show) return null;

  return (
    <div className="fixed top-24 right-10 z-[60] animate-in slide-in-from-right duration-300">
      <div className="bg-gray-900 text-white px-6 py-4 rounded-2xl shadow-2xl border border-gray-700 flex items-center gap-3">
        <div className="bg-green-500 rounded-full p-1">
          <svg className="w-4 h-4 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="3" d="M5 13l4 4L19 7" />
          </svg>
        </div>
        <div>
          <p className="text-xs text-gray-400 font-medium">Başarıyla eklendi</p>
          <p className="text-sm font-bold">{productName}</p>
        </div>
      </div>
    </div>
  );
}