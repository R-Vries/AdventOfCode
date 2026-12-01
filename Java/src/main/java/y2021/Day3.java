package main.java.y2021;

import main.java.framework.Solver;

import java.util.List;

public class Day3 extends Solver<String[]> {
    @Override
    public String[] parse(List<String> input) {
        return input.toArray(new String[0]);
    }

    /**
     * First, create an array storing the number of ones in a column.
     * Then calculate the gamma and epsilon rate
     */
    @Override
    public Number part1(String[] data) {
        int[] ones = countOnes(data);

        String gamma = "";
        String epsilon = "";

        int boundary = data.length / 2;
        for (int one : ones) {
            if (one > boundary) {
                gamma += "1";
                epsilon += "0";
            } else {
                gamma += "0";
                epsilon += "1";
            }
        }
        return Integer.parseInt(gamma, 2) * Integer.parseInt(epsilon, 2);
    }

    @Override
    public Number part2(String[] data) {
        //problem: not rechecking the number of ones after filtering

        int[] ones = countOnes(data);   //[4, 8, 3, 9, 14, 2] (b12) -> [0, 1, 0, 1, 1, 0]
        int boundary = data.length / 2;
        //convert ones to a binary number string
        String binary = convertToBinary(ones, boundary);

        List<String> oxygen = new java.util.ArrayList<>(List.of(data.clone()));
        List<String> co2 = new java.util.ArrayList<>(List.of(data.clone()));

        String oxygenRating = "";
        String co2Rating = "";

        for (int i = 0; i < binary.length(); i++) {
            List<String> temp = new java.util.ArrayList<>(oxygen);
            for (String number: temp) {
                char toKeep = binary.charAt(i) == '2' ? '1' : binary.charAt(i);
                if (number.charAt(i) != toKeep) {
                    oxygen.remove(number);
                }
                if (oxygen.size() == 1) {
                    oxygenRating = oxygen.getFirst();
                }
            }
            List<String> temp2 = new java.util.ArrayList<>(co2);
            for (String number: temp2) {
                char toKeep = binary.charAt(i) == '2' ? '0' : binary.charAt(i);
                if (number.charAt(i) == toKeep) {
                    co2.remove(number);
                }
                if (co2.size() == 1) {
                    co2Rating = co2.getFirst();
                }
            }
        }
        return Integer.parseInt(oxygenRating, 2) * Integer.parseInt(co2Rating, 2);
    }

    private static String convertToBinary(int[] ones, int boundary) {
        StringBuilder binary = new StringBuilder();
        for (int amount: ones) {
            if (amount == boundary) {
                binary.append("2");
            } else if (amount > boundary){
                binary.append("1");
            } else {
                binary.append("0");
            }
        }
        return binary.toString();
    }

    private static int[] countOnes(String[] data) {
        int[] ones = new int[data[0].length()];
        for (String number : data) {
            for (int i = 0; i < number.length(); i++) {
                if (number.charAt(i) == '1') {
                    ones[i]++;
                }
            }
        }
        return ones;
    }
}
