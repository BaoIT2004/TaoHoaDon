export interface ApiResponse<T> {
  statusCode: number
  status: boolean
  message: string
  data: T | null
  errors: string[]
}
