import { FormEvent, ReactNode, useCallback, useEffect, useState } from 'react';
import { api, Branch, Franchise, Product } from './api';

const isStock = (v: string) => /^\d+$/.test(v) && Number(v) <= 2147483647;
const message = (e: unknown) => (e instanceof Error ? e.message : 'Unexpected error.');

interface Props<T> {
  title: string;
  load: () => Promise<T[]>;
  create: (name: string, stock: number) => Promise<unknown>;
  render: (item: T, reload: () => Promise<void>) => ReactNode;
  withStock?: boolean;
}

function Screen<T extends { id: number }>({ title, load, create, render, withStock }: Props<T>) {
  const [items, setItems] = useState<T[]>([]);
  const [name, setName] = useState('');
  const [stock, setStock] = useState('0');
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');

  const reload = useCallback(async () => {
    try { setItems(await load()); setError(''); }
    catch (e) { setError(message(e)); }
    finally { setLoading(false); }
  }, [load]);

  useEffect(() => { void reload(); }, [reload]);

  async function submit(e: FormEvent) {
    e.preventDefault();
    setNotice('');
    if (!name.trim()) return setError('Name is required.');
    if (withStock && !isStock(stock)) return setError('Stock must be a whole number, 0 or greater.');
    setSaving(true);
    try {
      await create(name.trim(), Number(stock));
      setName(''); setStock('0');
      await reload();
      setNotice('Created successfully.');
    } catch (err) { setError(message(err)); }
    finally { setSaving(false); }
  }

  return (
    <section>
      <h2>{title}</h2>
      <form onSubmit={submit}>
        <input aria-label="Name" placeholder="Name" maxLength={120} value={name} onChange={e => setName(e.target.value)} />
        {withStock && <input aria-label="Stock" type="number" min={0} value={stock} onChange={e => setStock(e.target.value)} />}
        <button disabled={saving}>{saving ? 'Saving…' : 'Create'}</button>
      </form>
      {error && <p role="alert" className="error">{error}</p>}
      {notice && <p role="status" className="ok">{notice}</p>}
      {loading ? <p>Loading…</p> : items.length === 0 ? <p>No records yet.</p> : (
        <ul>{items.map(i => <li key={i.id}>{render(i, reload)}</li>)}</ul>
      )}
    </section>
  );
}

function StockRow({ product, reload }: { product: Product; reload: () => Promise<void> }) {
  const [stock, setStock] = useState(String(product.stock));
  const [saving, setSaving] = useState(false);
  const [feedback, setFeedback] = useState('');

  async function save() {
    if (!isStock(stock)) return setFeedback('Invalid stock.');
    setSaving(true); setFeedback('');
    try { await api.updateStock(product.id, Number(stock)); await reload(); setFeedback('Stock updated.'); }
    catch (e) { setFeedback(message(e)); }
    finally { setSaving(false); }
  }

  return (
    <>
      <span>{product.name}</span>
      <input aria-label={`Stock of ${product.name}`} type="number" min={0} value={stock} onChange={e => setStock(e.target.value)} />
      <button disabled={saving} onClick={save}>{saving ? 'Saving…' : 'Update stock'}</button>
      <small role="status">{feedback}</small>
    </>
  );
}

function DeleteFranchise({ franchise, reload }: { franchise: Franchise; reload: () => Promise<void> }) {
  const [deleting, setDeleting] = useState(false);
  const [error, setError] = useState('');

  async function remove() {
    if (!window.confirm(`Delete "${franchise.name}" with all its branches and products?`)) return;
    setDeleting(true); setError('');
    try { await api.deleteFranchise(franchise.id); await reload(); }
    catch (e) { setError(message(e)); setDeleting(false); }
  }

  return (
    <>
      <button disabled={deleting} onClick={remove}>{deleting ? 'Deleting…' : 'Delete'}</button>
      {error && <small role="alert" className="error">{error}</small>}
    </>
  );
}

export default function App() {
  const [franchise, setFranchise] = useState<Franchise>();
  const [branch, setBranch] = useState<Branch>();
  const loadBranches = useCallback(() => api.branches(franchise!.id), [franchise]);
  const loadProducts = useCallback(() => api.products(branch!.id), [branch]);

  return (
    <main>
      <nav>
        <button onClick={() => { setFranchise(undefined); setBranch(undefined); }}>Franchises</button>
        {franchise && <button onClick={() => setBranch(undefined)}>{franchise.name}</button>}
        {branch && <span>{branch.name}</span>}
      </nav>
      {!franchise ? (
        <Screen<Franchise> key="f" title="Franchises" load={api.franchises} create={n => api.createFranchise(n)}
          render={(f, reload) => (
            <>
              <button onClick={() => setFranchise(f)}>{f.name}</button>
              <DeleteFranchise franchise={f} reload={reload} />
            </>
          )} />
      ) : !branch ? (
        <Screen<Branch> key="b" title="Branches" load={loadBranches} create={n => api.createBranch(franchise.id, n)}
          render={b => <button onClick={() => setBranch(b)}>{b.name}</button>} />
      ) : (
        <Screen<Product> key="p" title="Products" withStock load={loadProducts}
          create={(n, s) => api.createProduct(branch.id, n, s)}
          render={(p, reload) => <StockRow product={p} reload={reload} />} />
      )}
    </main>
  );
}
