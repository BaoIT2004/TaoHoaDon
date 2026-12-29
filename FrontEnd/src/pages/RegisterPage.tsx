import { useState, type FormEvent } from "react";
import { Button } from "../components/Button";
import { Input } from "../components/Input";
import { AuthLayout, useAuth } from "../features/auth";

export function RegisterPage() {
  const { isLoading, error, successMessage, registerUser } = useAuth();
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [isAcceptedTerms, setIsAcceptedTerms] = useState(false);

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    void registerUser({ name, email, password, isAcceptedTerms });
  }

  return (
    <AuthLayout>
      <h1>Dang ky</h1>
      <form className="auth-form" onSubmit={handleSubmit}>
        <Input
          aria-label="Ho ten"
          placeholder="Ho ten"
          value={name}
          onChange={(event) => setName(event.target.value)}
          required
        />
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
          value={password}
          onChange={(event) => setPassword(event.target.value)}
          required
        />
        <label>
          <input
            type="checkbox"
            checked={isAcceptedTerms}
            onChange={(event) => setIsAcceptedTerms(event.target.checked)}
          />{" "}
          Dong y dieu khoan
        </label>
        {error && <p className="form-error">{error}</p>}
        {successMessage && <p className="form-success">{successMessage}</p>}
        <Button type="submit" disabled={isLoading || !isAcceptedTerms}>
          {isLoading ? "Dang xu ly..." : "Dang ky"}
        </Button>
      </form>
    </AuthLayout>
  );
}
