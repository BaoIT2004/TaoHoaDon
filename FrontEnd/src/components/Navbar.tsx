import { getCurrentUser } from "../api";

export function Navbar() {
  const user = getCurrentUser();

  return (
    <nav className="m-0 flex w-full flex-row items-center gap-4 border-b border-gray-600 bg-white px-6 py-3 shadow">
      <span className="text-sm text-gray-700">
        {user ? `${user.name}` : "Chưa đăng nhập"}
      </span>
    </nav>
  );
}
