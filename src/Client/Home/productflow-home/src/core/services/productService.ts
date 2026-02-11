import { IProduct, IApiResponse, IProductFilter } from "../types/product.types";


const GATEWAY_URL = process.env.NEXT_PUBLIC_GATEWAY_URL;

export const ProductService = {
  getAll: async (filter?: IProductFilter): Promise<IProduct[]> => {
  const queryParams = new URLSearchParams();


  if (filter) {
    if (filter.minPrice) queryParams.append("MinPrice", filter.minPrice.toString());
    if (filter.maxPrice) queryParams.append("MaxPrice", filter.maxPrice.toString());
    if (filter.categoryId) queryParams.append("CategoryId", filter.categoryId);
    queryParams.append("PageSize", (filter.pageSize || 5).toString());
    queryParams.append("PageNumber", (filter.pageNumber || 1).toString());
  }

  const response = await fetch(`${GATEWAY_URL}/Products?${queryParams.toString()}`, {
    headers: { "accept": "*/*" },
  });

    if (!response.ok) throw new Error("Veri çekilemedi");
    
   const result: IApiResponse<IProduct[]> = await response.json();
   if (Array.isArray(result)) {
      return result;
    }

    return result.data || [];
  },
    getBySlug: async (slug: string): Promise<IProduct | null> => {
    const response = await fetch(`${GATEWAY_URL}/Products/${slug}`, {
      headers: { 
        "accept": "*/*",
      }
    });

  if (!response.ok) return null;
  
  const result = await response.json();
  return result.data || result; 
},
};

