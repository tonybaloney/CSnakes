from typing import Any, Sequence


def _test_private() -> None:
    pass


def test_int_float(a: int, b: float) -> float:
    return a + b


def test_int_int(a: int, b: int) -> int:
    return a + b


def test_float_float(a: float, b: float) -> float:
    return a + b


def test_float_int(a: float, b: int) -> float:
    return a + b


def test_list_of_ints(a: list[int]) -> list[int]:
    return a


def test_two_strings(a: str, b: str) -> str:
    return a + b


def test_two_lists_of_strings(a: list[str], b: list[str]) -> list[str]:
    return a + b


def test_two_dicts(a: dict[str, int], b: dict[str, int]) -> dict[str, int]:
    return {**a, **b}


def test_bytes(a: bytes) -> bytes:
    return bytes(reversed(a))


async def test_bytes_async(a: bytes) -> bytes:
    return bytes(reversed(a))


def test_sequence(a: Sequence[int], start: int, end: int) -> Sequence[int]:
    assert a == [1, 2, 3]
    return range(start, end)


def test_none_result() -> None:
    pass


def test_var_tuple_result(
    ints: list[int], strs: list[str]
) -> tuple[tuple[int, str], ...]:
    return tuple(zip(ints, strs))


def test_any_var_tuple_result(a: list[Any]) -> tuple:
    return tuple(a)
