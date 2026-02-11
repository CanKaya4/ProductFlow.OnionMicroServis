const GATEWAY_URL = process.env.NEXT_PUBLIC_GATEWAY_URL;

export const CategoryService = {
  getAll: async () => {
    try {
      const response = await fetch(`${GATEWAY_URL}/api/Categories`, {
        method: "GET",
      });

      if (!response.ok) {
        throw new Error("Kategoriler çekilirken bir hata oluştu");
      }

     const result = await response.json();
     return result.data || result; 
    } catch (error) {
      console.error("CategoryService getAll Error:", error);
      return []; 
    }
  }
};