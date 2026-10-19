import numpy as np
import matplotlib.pyplot as plt


def test_acc(x, true_res, perceptron):
    a = perceptron.predict(x)
    b = np.array(true_res)
    sm = 0
    for i in range(len(x)):
        if a[i] == b[i]:
            sm += 1
    return sm / len(x)


class Sign:
    @staticmethod
    def fn(x):
        return np.where(x >= 0, 1.0, -1.0)

    @staticmethod
    def dfn(x):
        return np.ones_like(x)


class ReLU:
    @staticmethod
    def fn(x):
        return np.maximum(0.0, x)

    @staticmethod
    def dfn(x):
        return np.where(x >= 0, 1.0, 0.0)


class Layer:
    def __init__(self, num_neurons, activation, prev_layer=None, num_inputs=None):
        if num_inputs is None and prev_layer is None:
            raise Exception('Нужна размерность входного слоя!')
        if num_inputs is not None and prev_layer is not None:
            print('Предупреждение: Размер входного слоя при переданном предыдущем слое игнорируется!')

        self.num_neurons = num_neurons
        self.activation = activation
        self.prev_layer = prev_layer

        if prev_layer is not None:
            num_inputs = prev_layer.num_neurons

        self.weights = np.random.randn(num_neurons, num_inputs + 1)
        self._last_x = None
        self._last_a = None

    def predict(self, x):
        self._last_x = np.concatenate(([1], x))
        self._last_a = self.weights @ self._last_x
        return self.activation.fn(self._last_a)

    def get_err(self, err_next_layer):
        return self.weights.T @ (err_next_layer * self.activation.dfn(self._last_a))

    def update(self, lr, err):
        delta = err * self.activation.dfn(self._last_a)
        self.weights -= lr * np.outer(delta, self._last_x)


class Perceptron:
    def __init__(self, first_layer, last_layer, learn_rate=0.8):
        self.learn_rate = learn_rate
        self.layers = [last_layer]

        layer = last_layer.prev_layer
        while layer is not first_layer:
            if layer is None:
                raise Exception('Слои не согласованы!')
            self.layers = [layer] + self.layers
            layer =

        self.layers = [layer] + self.layers

    def predict_one(self, x):
        for layer in self.layers:
            x = layer.predict(x)
        return x

    def predict(self, x):
        return np.array([self.predict_one(i) for i in x])

    def fit_one(self, x, true_res):
        res = self.predict_one(x)
        err = res - true_res

        for ind in range(len(self.layers) - 1, -1, -1):
            layer = self.layers[ind]
            err_next = layer.get_err(err)[1:]
            layer.update(self.learn_rate, err)
            err = err_next

    def fit(self, x, true_res, epochs=100, silent=False):
        x = np.array(x)
        for ep in range(epochs):
            for i in range(len(x)):
                self.fit_one(x[i], true_res[i])

            if not silent:
                print(f'Эпоха: {ep}')


np.random.seed(100)
n = 300

x = 4 * np.random.rand(n, 2) - 2

mask = x[:, 1] ** 2 < x[:, 0] + 1
fn = np.where(mask, 1, -1)

plt.scatter(x[mask, 0],  x[mask, 1],  c='r')  # ниже прямой
plt.scatter(x[~mask, 0], x[~mask, 1], c='b')  # выше/на прямой

plt.show()

l1 = Layer(3, Sign, num_inputs=2)
l2 = Layer(3, Sign, prev_layer=l1)
l3 = Layer(1, Sign, prev_layer=l2)
p = Perceptron(l1, l3)
p.fit(x, fn, 100)

print()
print('Точность:', test_acc(x, fn, p))
print()

for i in range(n):
    if p.predict_one(x[i]) > 0:
        plt.scatter(*x[i], c='r')
    else:
        plt.scatter(*x[i], c='b')
plt.show()
