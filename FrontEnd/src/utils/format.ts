export function getErrorMessage(error: unknown, fallback = 'Co loi xay ra') {
  if (error instanceof Error && error.message) {
    return error.message
  }

  return fallback
}
