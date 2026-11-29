using System.Collections;
using System.Collections.Generic;

namespace ResourceExtractor;

public interface IZeroList : IEnumerable;
public class ZeroList<T>(IEnumerable<T> enumerable) : List<T>(enumerable), IZeroList;
