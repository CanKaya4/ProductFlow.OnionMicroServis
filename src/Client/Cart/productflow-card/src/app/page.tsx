"use client";
import { useEffect, useState } from "react";
import { ICartItem } from "@/types/cart.type";
import CartItemCard from "@/components/CartItemCard";
import CartSummary from "@/components/CartSummary";

export default function CartPage() {
  const [cartItems, setCartItems] = useState<ICartItem[]>([]);

  useEffect(() => {
    const savedCart = localStorage.getItem("cart");
    if (savedCart) {
      try { setCartItems(JSON.parse(savedCart)); } 
      catch (e) { console.error("Hata:", e); }
    } 

    const handleStorageChange = () => {
      const updated = localStorage.getItem("cart");
      if (updated) setCartItems(JSON.parse(updated));
    };

    window.addEventListener("storage", handleStorageChange);
    return () => window.removeEventListener("storage", handleStorageChange);
  }, []);

  const removeItem = (index: number) => {
    const updated = cartItems.filter((_, i) => i !== index);
    updateCartState(updated);
  };

  const updateQuantity = (index: number, delta: number) => {
    const updated = [...cartItems];
    const newQty = (updated[index].quantity || 1) + delta;
    if (newQty > 0) {
      updated[index].quantity = newQty;
      updateCartState(updated);
    } else {
      removeItem(index);
    }
  };

  const updateCartState = (newCart: ICartItem[]) => {
    setCartItems(newCart);
    localStorage.setItem("cart", JSON.stringify(newCart));
  };

  const totalPrice = cartItems.reduce((acc, curr) => acc + (curr.price * (curr.quantity || 1)), 0);

  return (
    <div className="min-h-screen bg-[#f8f9fb] py-12 px-4 sm:px-6 lg:px-8 font-sans text-gray-900">
      <div className="max-w-6xl mx-auto">
        <div className="flex flex-col md:flex-row md:items-end justify-between mb-10 gap-4">
          <div>
            <h1 className="text-4xl font-extrabold tracking-tight">Sepetim</h1>
            <p className="text-gray-500 mt-2">{cartItems.length} Ürün seçildi.</p>
          </div>
          <button onClick={() => window.location.href = "/"} className="text-indigo-600 font-bold">← Alışverişe Devam Et</button>
        </div>

        {cartItems.length === 0 ? (
          <div className="bg-white rounded-[2.5rem] p-20 shadow-sm border border-gray-100 text-center">
            <h2 className="text-2xl font-bold">Sepetiniz Boş</h2>
            <button onClick={() => window.location.href = "/"} className="bg-gray-900 text-white px-10 py-4 rounded-2xl font-bold mt-8">Mağazaya Git</button>
          </div>
        ) : (
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-10">
            <div className="lg:col-span-2 space-y-6">
              {cartItems.map((item, index) => (
                <CartItemCard 
                  key={`${item.id}-${index}`} 
                  item={item} 
                  index={index} 
                  onUpdateQuantity={updateQuantity} 
                  onRemove={removeItem} 
                />
              ))}
              <button onClick={() => updateCartState([])} className="text-gray-400 text-xs font-bold uppercase tracking-widest pl-4">Sepeti Boşalt</button>
            </div>
            <CartSummary totalPrice={totalPrice} />
          </div>
        )}
      </div>
    </div>
  );
}