import React from 'react';
import { Button } from './Button';
import { Card } from './Card';
import { Input } from './Input';

export const SampleThemeUsage: React.FC = () => (
  <div className="min-h-screen bg-beige flex flex-col items-center justify-center gap-8">
    <Card className="max-w-md w-full">
      <h2 className="text-2xl font-bold text-olive mb-4">Olive &amp; Beige Theme Demo</h2>
      <Input label="Email" placeholder="you@example.com" />
      <div className="flex gap-4 mt-4">
        <Button variant="primary">Primary</Button>
        <Button variant="secondary">Secondary</Button>
      </div>
    </Card>
  </div>
);
