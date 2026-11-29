import { locationCommands } from "@/entities/location";
import { QUERY_KEYS } from "@/entities/location/query-keys";
import { useQueryClient, useMutation } from "@tanstack/react-query";
import { toast } from "sonner";

export const useDeleteLocation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => locationCommands.deleteLocation(id),
    onSettled: async () => {
      await queryClient.invalidateQueries({
        queryKey: [QUERY_KEYS.LOCATIONS],
      });
    },
    onSuccess: async () => {
      toast.success("Локация удалена");
    },
    onError: (error) => {
      toast.error(
        error instanceof Error ? error.message : "Неизвестная ошибка",
      );
    },
  });
};
