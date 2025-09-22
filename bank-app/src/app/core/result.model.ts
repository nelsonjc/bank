export interface ResultModel<T> {
  success: boolean;
  data: T | null;
  error: string | null;
}

export interface ResultFilterModel<T> {
  data: ResultModel<T>
  paginationInfo: PaginationInfo
}

export interface PaginationInfo {
  currentPage: number
  totalPage: number
  pageSize: number
  totalRecords: number
  previousPage: boolean
  nextPage: boolean
}