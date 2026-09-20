import org.junit.After;
import org.junit.Before;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.junit.runners.Parameterized;
import org.junit.runners.Parameterized.Parameters;

import java.util.Arrays;
import java.util.Collection;

import static org.junit.Assert.assertEquals;

@RunWith(Parameterized.class)
public class ParamTests {
    private Calculator calc;

    @Before
    public void setUp() {
        System.out.println(">> setUp");
        calc = new Calculator();
    }

    @After
    public void tearDown() {
        System.out.println("<< tearDown");
        calc = null;
    }

    @Parameters(name = "{index}: add({0},{1})={2}")
    public static Collection<Object[]> data() {
        return Arrays.asList(new Object[][]{
                {1, 2, 3.0},
                {5, 5, 10.0},
                {-3, 3, 0.0},
                {0, 0, 0.0},
                {100, 1, 101.0}
        });
    }

    private final double a, b, expected;

    public ParamTests(double a, double b, double expected) {
        this.a = a;
        this.b = b;
        this.expected = expected;
    }

    @Test
    public void testAdd() {
        assertEquals(expected, calc.add(a, b), 1e-9);
    }
}