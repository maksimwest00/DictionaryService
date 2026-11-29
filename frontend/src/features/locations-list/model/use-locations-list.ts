import { locationQueries } from "@/entities/location";
import { EnvelopeError } from "@/shared/api/errors";
import { useInfiniteQuery } from "@tanstack/react-query";
import { RefCallback, useCallback } from "react";

const PAGE_SIZE = 2;

export const useLocationsList = () => {
  const {
    data,
    isSuccess,
    isPending,
    error,
    isError,
    refetch,
    fetchNextPage,
    isFetchingNextPage,
    hasNextPage,
  } = useInfiniteQuery({
    ...locationQueries.getLocationsInfiniteOptions({ pageSize: PAGE_SIZE }),
  });

  const cursorRef: RefCallback<HTMLDivElement> = useCallback(
    (el) => {
      const observer = new IntersectionObserver(
        (entries) => {
          if (entries[0].isIntersecting && hasNextPage && !isFetchingNextPage) {
            fetchNextPage();
          }
        },
        {
          threshold: 0.5,
        },
      );
      if (el) {
        observer.observe(el);
        return () => observer.disconnect();
      }
    },
    [fetchNextPage, hasNextPage, isFetchingNextPage],
  );

  return {
    locations: isSuccess ? data.data : [],
    totalCount: isSuccess ? data.totalCount : 0,
    isSuccess,
    isPending,
    error: error instanceof EnvelopeError ? error : undefined,
    isError: isError,
    refetch,
    fetchNextPage,
    isFetchingNextPage,
    hasNextPage,
    cursorRef,
  };
};
