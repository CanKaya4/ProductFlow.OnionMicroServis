"use client";
import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
export default function CartButton() {
  const [cartCount, setCartCount] = useState(0);
  const router = useRouter();
  useEffect(() => {
    const updateCount = () => {
      const cart = JSON.parse(localStorage.getItem("cart") || "[]");
      setCartCount(cart.length);
    };

    updateCount();
    window.addEventListener("storage", updateCount);
    window.addEventListener("ADD_TO_CART", updateCount);
    
    return () => {
      window.removeEventListener("storage", updateCount);
      window.removeEventListener("ADD_TO_CART", updateCount);
    };
  }, []);

  return (
    <button 
      onClick={() => window.location.href = "/cart"} 
      className="relative p-4 bg-white border border-gray-100 rounded-2xl shadow-sm hover:shadow-md hover:border-indigo-600 transition-all group active:scale-95"
    >
      <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 text-gray-600 group-hover:text-indigo-600 transition-colors" fill="none" viewBox="0 0 24 24" stroke="currentColor">
        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z" />
      </svg>
      {cartCount > 0 && (
        <span className="absolute -top-1 -right-1 bg-red-500 text-white text-[10px] w-6 h-6 flex items-center justify-center rounded-full border-2 border-white font-bold shadow-sm">
          {cartCount}
        </span>
      )}
    </button>
  );
}