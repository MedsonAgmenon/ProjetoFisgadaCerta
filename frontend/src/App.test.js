/* C4: smoke test real — verifica que o app renderiza sem crash */
import { render } from '@testing-library/react';
import App from './App';

test('renderiza o app sem crash', () => {
  render(<App />);
  expect(document.body).toBeTruthy();
});
