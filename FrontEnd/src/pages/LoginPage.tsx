import { useState, type FormEvent } from "react";
import { AuthLayout, useAuth } from "../features/auth";
import { Input } from "../components/Input";
import { Button } from "../components/Button";
import { useNavigate } from "react-router-dom";

export function LoginPage() {
  const { isLoading, error, successMessage, loginUser } = useAuth();
  const [email, setEmail] = useState("");
  const [passwordHash, setPassword] = useState("");
  const navigate = useNavigate();
  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    const success = await loginUser({
      email,
      passwordHash,
    });
    if (success) {
      navigate("/", { replace: true });
    }
  }

  return (
    <AuthLayout>
      <h1>Dang nhap</h1>
      <form className="auth-form" onSubmit={handleSubmit}>
        <Input
          aria-label="Email"
          type="email"
          placeholder="Email"
          value={email}
          onChange={(event) => setEmail(event.target.value)}
          required
        />
        <Input
          aria-label="Mat khau"
          type="password"
          placeholder="Mat khau"
          value={passwordHash}
          onChange={(event) => setPassword(event.target.value)}
          required
        />
        {error && <p className="form-error">{error}</p>}
        {successMessage && <p className="form-success">{successMessage}</p>}
        <Button type="submit" disabled={isLoading}>
          {isLoading ? "Dang xu ly..." : "Dang nhap"}
        </Button>
      </form>
    </AuthLayout>
  );
}
