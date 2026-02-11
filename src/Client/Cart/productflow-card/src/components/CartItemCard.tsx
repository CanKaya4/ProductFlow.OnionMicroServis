"use client";
import Image from "next/image";
import { ICartItem } from "@/types/cart.type";

interface Props {
  item: ICartItem;
  index: number;
  onUpdateQuantity: (index: number, delta: number) => void;
  onRemove: (index: number) => void;
}

export default function CartItemCard({ item, index, onUpdateQuantity, onRemove }: Props) {
  const getImageUrl = (url?: string) => {
    const placeholder = "https://images.pexels.com/photos/28216688/pexels-photo-28216688.png";
    if (url && url !== "string" && (url.startsWith('http') || url.startsWith('/'))) return url;
    return placeholder;
  };

  return (
    <div className="bg-white p-4 sm:p-6 rounded-[2rem] flex items-center shadow-sm border border-transparent hover:border-indigo-100 transition-all group">
      <div className="h-28 w-28 relative overflow-hidden bg-gray-50 rounded-2xl flex-shrink-0 border border-gray-100">
        <Image src={getImageUrl(item.imageUrl)} alt={item.name} fill className="object-cover" />
      </div>

      <div className="ml-6 flex-1">
        <div className="flex justify-between items-start">
          <div>
            <h3 className="text-xl font-bold text-gray-800 leading-tight mb-1">{item.name}</h3>
            <p className="text-xs text-gray-400 font-mono tracking-widest uppercase text-[10px]">ID: {item.id.substring(0, 8)}</p>
          </div>
          <div className="text-right">
            <span className="text-xl font-black text-gray-900 block">
              {(item.price * (item.quantity || 1)).toLocaleString('tr-TR')} TL
            </span>
            {(item.quantity || 1) > 1 && (
              <span className="text-xs text-gray-400 font-medium italic text-[11px]">Adet: {item.price} TL</span>
            )}
          </div>
        </div>

        <div className="mt-6 flex justify-between items-center">
          <button onClick={() => onRemove(index)} className="text-gray-400 hover:text-red-500 text-xs font-bold transition-colors uppercase">
            Ürünü Kaldır
          </button>

          <div className="flex items-center space-x-4 bg-gray-50 px-4 py-2 rounded-xl border border-gray-100 font-sans">
            <button onClick={() => onUpdateQuantity(index, -1)} className="text-gray-400 hover:text-indigo-600 font-bold transition-colors w-4">-</button>
            <span className="font-bold text-sm text-gray-700 w-4 text-center">{item.quantity || 1}</span>
            <button onClick={() => onUpdateQuantity(index, 1)} className="text-gray-400 hover:text-indigo-600 font-bold transition-colors w-4">+</button>
          </div>
        </div>
      </div>
    </div>
  );
}