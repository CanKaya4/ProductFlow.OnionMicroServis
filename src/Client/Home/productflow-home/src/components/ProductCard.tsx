import { IProduct } from "@/core/types/product.types";
import { useRouter } from "next/navigation";
import Image from "next/image";

interface ProductCardProps {
  product: IProduct;
  onAddToCart: (product: IProduct) => void;
}
export default function ProductCard({ product, onAddToCart }: ProductCardProps) {
  const router = useRouter();
const isValidUrl = 
    product.imageUrl && 
    product.imageUrl !== "string" && 
    (product.imageUrl.startsWith('http') || product.imageUrl.startsWith('/'));

    const displayImage = isValidUrl 
    ? product.imageUrl 
    : "https://images.pexels.com/photos/28216688/pexels-photo-28216688.png";
const handleButtonClick = (e: React.MouseEvent) => {
  e.preventDefault(); 
  e.stopPropagation(); 

  try {
    if (typeof window !== 'undefined') {
      const rawCart = localStorage.getItem("cart");
      const existingCart = rawCart ? JSON.parse(rawCart) : [];
 const productForCart = {
          ...product,
          image: displayImage 
        };

        const updatedCart = [...existingCart, productForCart];

      localStorage.setItem("cart", JSON.stringify(updatedCart));

      window.dispatchEvent(new CustomEvent("ADD_TO_CART", { detail: product }));
    

      if (onAddToCart) {
        onAddToCart(product);
      }
    }
  } catch (error) {
    console.error("LocalStorage hatası:", error);
  }
};
  return (
    <div onClick={() => router.push(`/product/${product.slug}`)} 
  className="cursor-pointer group"
>
      
    <div className="group relative bg-white border border-gray-100 rounded-2xl p-4 shadow-sm hover:shadow-xl transition-all duration-300 ease-in-out transform hover:-translate-y-1">
      <div className="aspect-square w-full overflow-hidden rounded-xl bg-gray-50 mb-4 flex items-center justify-center relative">
         
       <Image
  src={isValidUrl ? product.imageUrl : "https://images.pexels.com/photos/28216688/pexels-photo-28216688.png"}
    alt={product.name}
    fill
    className="object-cover group-hover:scale-105 transition-transform duration-500"
    sizes="(max-width: 768px) 100vw, (max-width: 1200px) 50vw, 25vw"
  />
        <span className="absolute top-2 left-2 bg-indigo-600 text-white text-[10px] font-bold px-2 py-1 rounded-full uppercase tracking-wider">
          Yeni
        </span>
      </div>

      <div className="space-y-1">
        <h3 className="text-sm font-medium text-gray-700 truncate group-hover:text-indigo-600 transition-colors">
          {product.name}
        </h3>
        <p className="text-xs text-gray-400 line-clamp-1">
          {product.description || "Kaliteli tekstil ürünü."}
        </p>
      </div>

      <div className="mt-4 flex items-center justify-between">
        <div className="flex flex-col">
          <span className="text-lg font-bold text-gray-900">
            {product.price.toLocaleString('tr-TR')} TL
          </span>
          <span className="text-[10px] text-green-600 font-semibold">Ücretsiz Kargo</span>
        </div>
        
       <button
        onClick={handleButtonClick}
        className="bg-gray-900 text-white p-2 rounded-lg hover:bg-indigo-600 transition-colors"
      >
        <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
        </svg>
      </button>
      </div>
    </div>
    </div>
  );
}