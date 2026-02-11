import { IProduct, IApiResponse } from "../types/product.types";


const GATEWAY_URL = process.env.NEXT_PUBLIC_GATEWAY_URL;

export const ProductService = {
  getAll: async (): Promise<IProduct[]> => {
    const response = await fetch(`${GATEWAY_URL}/Products`, {
      headers: { "accept": "*/*" },
    });

    if (!response.ok) throw new Error("Veri çekilemedi");
    
   const result: IApiResponse<IProduct[]> = await response.json();
   if (Array.isArray(result)) {
      return result;
    }

    return result.data || [];
  },
};