import org.junit.*;

import static org.junit.Assert.*;


public class AllTests {
    private Calculator calc;
    private Stack stack;

    @Before
    public void setUp() {
        System.out.println(">> setUp");
        calc = new Calculator();
        stack = new Stack(3);
    }

    @After
    public void tearDown() {
        System.out.println("<< tearDown");
        calc = null;
        stack = null;
    }

    // TestsCalc

    @Test
    public void testAddSubMul() {
        assertEquals(5.0, calc.add(2, 3), 1e-9);
        assertEquals(-1.0, calc.add(2, -3), 1e-9);
        assertEquals(7.0, calc.sub(10, 3), 1e-9);
        assertEquals(12.0, calc.mul(3, 4), 1e-9);
    }

    @Test
    public void testFactorial() {
        assertEquals(1L, calc.factorial(0));
        assertEquals(120L, calc.factorial(5));
        assertEquals(3628800L, calc.factorial(10));
    }

    @Test
    public void testStackPushPop() {
        assertTrue(stack.empty());        // пустой
        stack.push(1);
        stack.push(2);
        assertEquals(2, stack.size());
        assertFalse(stack.empty());       // уже не пустой
        assertEquals(2, stack.top());
        assertEquals(2, stack.pop());
        assertEquals(1, stack.pop());
        assertTrue(stack.empty());
    }

    @Test
    public void testStackLifoOrder() {
        stack.push(1);
        stack.push(2);
        stack.push(3);
        assertEquals(3, stack.pop());
        assertEquals(2, stack.pop());
        assertEquals(1, stack.pop());
        assertTrue(stack.empty());
    }

    @Test(expected = IllegalArgumentException.class)
    public void testDivByZero() {
        calc.div(1, 0);
    }

    @Test(expected = IllegalArgumentException.class)
    public void testNegativeFactorial() {
        calc.factorial(-1);
    }

    @Test(timeout = 10)
    public void testFastAddLoop() {
        for (int i = 0; i <= 10000; i++)
            assertEquals(2432902008176640000L, calc.factorial(20));
    }

    // TestsStack

    @Test(expected = IllegalArgumentException.class)
    public void testZeroCapacityStack() {
        new Stack(0);
    }

    @Test(expected = IllegalStateException.class)
    public void testStackOverflow() {
        Stack s = new Stack(1);
        s.push(1);
        s.push(2);
    }

    @Test(expected = java.util.NoSuchElementException.class)
    public void testStackUnderflow() {
        new Stack(1).pop();
    }
}