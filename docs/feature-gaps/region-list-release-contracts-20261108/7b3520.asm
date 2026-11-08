  7b3520:	55                   	push   rbp
  7b3521:	48 89 e5             	mov    rbp,rsp
  7b3524:	48 83 ec 10          	sub    rsp,0x10
  7b3528:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7b352c:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  7b352f:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  7b3532:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b3536:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b353a:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  7b353d:	48 98                	cdqe
  7b353f:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b3546:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b354a:	be 00 00 00 00       	mov    esi,0x0
  7b354f:	48 89 c7             	mov    rdi,rax
  7b3552:	e8 43 82 ff ff       	call   7ab79a
  7b3557:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b355b:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b355f:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  7b3562:	48 98                	cdqe
  7b3564:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b356b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b356f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  7b3572:	85 c0                	test   eax,eax
  7b3574:	78 6a                	js     7b35e0
  7b3576:	48 8b 05 eb a9 6d 01 	mov    rax,QWORD PTR [rip+0x16da9eb]        # 1e8df68
  7b357d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7b3580:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b3584:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  7b3588:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  7b358b:	48 98                	cdqe
  7b358d:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b3594:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7b3598:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7b359b:	48 98                	cdqe
  7b359d:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  7b35a4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7b35a8:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  7b35ac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b35b0:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  7b35b4:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  7b35b7:	48 98                	cdqe
  7b35b9:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b35c0:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  7b35c4:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  7b35c7:	48 98                	cdqe
  7b35c9:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  7b35d0:	48 01 c2             	add    rdx,rax
  7b35d3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  7b35d6:	89 c6                	mov    esi,eax
  7b35d8:	48 89 d7             	mov    rdi,rdx
  7b35db:	e8 1c bf f1 ff       	call   6cf4fc
  7b35e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b35e4:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  7b35e8:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  7b35eb:	48 98                	cdqe
  7b35ed:	48 69 c0 f4 00 00 00 	imul   rax,rax,0xf4
  7b35f4:	48 01 c2             	add    rdx,rax
  7b35f7:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  7b35fa:	89 c6                	mov    esi,eax
  7b35fc:	48 89 d7             	mov    rdi,rdx
  7b35ff:	e8 d6 73 ff ff       	call   7aa9da
  7b3604:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b3608:	48 8d 50 18          	lea    rdx,[rax+0x18]
  7b360c:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  7b360f:	89 c6                	mov    esi,eax
  7b3611:	48 89 d7             	mov    rdi,rdx
  7b3614:	e8 75 da 7a 00       	call   f6108e
  7b3619:	c9                   	leave
  7b361a:	c3                   	ret
