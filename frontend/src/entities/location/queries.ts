import { infiniteQueryOptions } from "@tanstack/react-query";
import { locationsApi } from "./api";
import { PagedResult } from "@/shared/api/paged-result";
import { LocationListItemResponse } from "./schemas";
import { QUERY_KEYS } from "./query-keys";

export const locationQueries = {
  getLocationsInfiniteOptions: ({ pageSize }: { pageSize: number }) => {
    return infiniteQueryOptions({
      queryKey: [QUERY_KEYS.LOCATIONS],
      queryFn: ({ pageParam }) => {
        return locationsApi.getLocations({ page: pageParam, pageSize });
      },
      initialPageParam: 1,
      getNextPageParam: (response) => {
        const result = response.data;
        const totalPages = response.totalCount / response.pageSize;
        if (!result || response.pageNumber >= totalPages) {
          return undefined;
        }
        return response.pageNumber + 1;
      },
      select: (data): PagedResult<LocationListItemResponse> => {
        return {
          data: data.pages.flatMap((page) => page?.data ?? []),
          totalCount: data.pages[0]?.totalCount ?? 0,
          pageNumber: data.pages[0]?.pageNumber ?? 1,
          pageSize: data.pages[0]?.pageSize ?? pageSize,
        };
      },
    });
  },
};
