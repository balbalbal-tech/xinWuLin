
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000070f662 <.data+0x30f662>:
  70f662:	83 7d 28 00          	cmp    DWORD PTR [rbp+0x28],0x0
  70f666:	74 4b                	je     0x70f6b3
  70f668:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  70f66c:	7e 20                	jle    0x70f68e
  70f66e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f672:	8b 58 2c             	mov    ebx,DWORD PTR [rax+0x2c]
  70f675:	48 8b 05 ec e8 77 01 	mov    rax,QWORD PTR [rip+0x177e8ec]        # 0x1e8df68
  70f67c:	48 89 c7             	mov    rdi,rax
  70f67f:	e8 06 54 dc ff       	call   0x4d4a8a
  70f684:	8d 14 03             	lea    edx,[rbx+rax*1]
  70f687:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f68b:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  70f68e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  70f692:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f699:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  70f69c:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  70f69f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f6a3:	48 89 c6             	mov    rsi,rax
  70f6a6:	48 89 df             	mov    rdi,rbx
  70f6a9:	e8 3a c0 ef ff       	call   0x60b6e8
  70f6ae:	e9 e5 00 00 00       	jmp    0x70f798
  70f6b3:	83 7d 10 ff          	cmp    DWORD PTR [rbp+0x10],0xffffffff
  70f6b7:	75 25                	jne    0x70f6de
  70f6b9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  70f6bd:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f6c4:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  70f6c7:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  70f6ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f6ce:	48 89 c6             	mov    rsi,rax
  70f6d1:	48 89 df             	mov    rdi,rbx
  70f6d4:	e8 83 c0 ef ff       	call   0x60b75c
  70f6d9:	e9 ba 00 00 00       	jmp    0x70f798
  70f6de:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  70f6e2:	7e 42                	jle    0x70f726
  70f6e4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f6e8:	8b 58 2c             	mov    ebx,DWORD PTR [rax+0x2c]
  70f6eb:	48 8b 05 76 e8 77 01 	mov    rax,QWORD PTR [rip+0x177e876]        # 0x1e8df68
  70f6f2:	48 89 c7             	mov    rdi,rax
  70f6f5:	e8 90 53 dc ff       	call   0x4d4a8a
  70f6fa:	8d 14 03             	lea    edx,[rbx+rax*1]
  70f6fd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f701:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  70f704:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  70f708:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f70f:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  70f712:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  70f715:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f719:	48 89 c6             	mov    rsi,rax
  70f71c:	48 89 df             	mov    rdi,rbx
  70f71f:	e8 8a bd ef ff       	call   0x60b4ae
  70f724:	eb 72                	jmp    0x70f798
  70f726:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f72a:	8b 70 1c             	mov    esi,DWORD PTR [rax+0x1c]
  70f72d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f731:	44 8b 48 2c          	mov    r9d,DWORD PTR [rax+0x2c]
  70f735:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f739:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  70f73c:	41 89 c0             	mov    r8d,eax
  70f73f:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  70f743:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  70f746:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  70f74a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  70f74e:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  70f755:	00
  70f756:	8b 7d 40             	mov    edi,DWORD PTR [rbp+0x40]
  70f759:	89 7c 24 10          	mov    DWORD PTR [rsp+0x10],edi
  70f75d:	48 8b 7d e0          	mov    rdi,QWORD PTR [rbp-0x20]
  70f761:	48 89 7c 24 08       	mov    QWORD PTR [rsp+0x8],rdi
  70f766:	89 34 24             	mov    DWORD PTR [rsp],esi
  70f769:	48 89 de             	mov    rsi,rbx
  70f76c:	48 89 c7             	mov    rdi,rax
  70f76f:	e8 3a 01 00 00       	call   0x70f8ae
  70f774:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  70f779:	74 1d                	je     0x70f798
  70f77b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f77f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f782:	48 83 c0 08          	add    rax,0x8
  70f786:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70f789:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  70f78d:	48 89 d7             	mov    rdi,rdx
  70f790:	ff d0                	call   rax
  70f792:	eb 04                	jmp    0x70f798
